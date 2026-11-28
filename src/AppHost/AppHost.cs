using System.Collections.Immutable;
using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddDapr();

// FIXED passwords: with WithDataVolume, a random Aspire password makes the second run
// fail to log in because the volume keeps the old password.
var pgPass = builder.AddParameter("pg-pass", "postgres", secret: true);
var mongoPass = builder.AddParameter("mongo-pass", "mongo", secret: true);
var rbUser = builder.AddParameter("rabbit-user", "guest");
var rbPass = builder.AddParameter("rabbit-pass", "guest", secret: true);
var jwtKey = builder.AddParameter("jwt-key", secret: true);   // >= 32 characters

var pg = builder.AddPostgres("pg", password: pgPass)
    .WithDataVolume().WithPgAdmin().WithLifetime(ContainerLifetime.Persistent);
var mongo = builder.AddMongoDB("mongo", password: mongoPass)
    .WithDataVolume().WithMongoExpress().WithLifetime(ContainerLifetime.Persistent);
var rabbit = builder.AddRabbitMQ("rabbit", rbUser, rbPass, port: 5672)
    .WithManagementPlugin().WithLifetime(ContainerLifetime.Persistent);

var identityDb = pg.AddDatabase("identitydb");
var uwDb = pg.AddDatabase("uwdb");
var policyDb = pg.AddDatabase("policydb");
var proposalDb = mongo.AddDatabase("proposaldb");

DaprSidecarOptions Dapr(string appId) => new()
{
    AppId = appId,
    ResourcesPaths = ImmutableHashSet.Create(Path.GetFullPath(
        Path.Combine(builder.AppHostDirectory, "..", "..", "dapr", "components")))
};

var identity = builder.AddDotnetProject("identity", "../Services/IdentityApi/IdentityApi.csproj")
    .WithReference(identityDb).WaitFor(identityDb)
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithDaprSidecar(Dapr("identity"));

var proposal = builder.AddDotnetProject("proposal", "../Services/ProposalApi/ProposalApi.csproj")
    .WithReference(proposalDb).WaitFor(proposalDb).WaitFor(rabbit)
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithDaprSidecar(Dapr("proposal"));

var uw = builder.AddDotnetProject("underwriting", "../Services/UnderwritingApi/UnderwritingApi.csproj")
    .WithReference(uwDb).WaitFor(uwDb).WaitFor(rabbit)
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithDaprSidecar(Dapr("underwriting"));

var policy = builder.AddDotnetProject("policy", "../Services/PolicyApi/PolicyApi.csproj")
    .WithReference(policyDb).WaitFor(policyDb).WaitFor(rabbit)
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithDaprSidecar(Dapr("policy"));

var gateway = builder.AddDotnetProject("gateway", "../Gateway/Gateway.csproj")
    .WithReference(identity).WithReference(proposal)
    .WithReference(uw).WithReference(policy)
    .WithExternalHttpEndpoints();

builder.AddJavaScriptApp("web", "../../web", "start")           // older Aspire: AddNpmApp
    .WaitFor(gateway)
    .WithHttpEndpoint(port: 4200, isProxied: false);

builder.Build().Run();