$ErrorActionPreference = "Stop"

function Exec([scriptblock]$cmd) {
    & $cmd
    if ($LASTEXITCODE -ne 0) { throw "Command failed: $cmd" }
}

# Must match the project TargetFramework (net10.0). Do NOT use "latest": NuGet latest is 11.0.0 (net11 only).
$aspNetVer = "10.0.0"

$services = "IdentityApi","ProposalApi","UnderwritingApi","PolicyApi"

function Ensure-Project([string]$template, [string]$name, [string]$out) {
    if (-not (Test-Path "$out/$name.csproj")) {
        Exec { dotnet new $template -n $name -o $out }
    }
}

# --- Templates (non-fatal if already installed) ---
dotnet new install Aspire.ProjectTemplates | Out-Null

# --- Solution + core projects ---
if (-not (Test-Path "Insurance.slnx")) { Exec { dotnet new sln -n Insurance } }
Ensure-Project "aspire-apphost" "AppHost" "src/AppHost"
Ensure-Project "aspire-servicedefaults" "ServiceDefaults" "src/ServiceDefaults"
Ensure-Project "web" "Gateway" "src/Gateway"

# --- Four business services ---
foreach ($s in $services) { Ensure-Project "webapi" $s "src/Services/$s" }

# --- Shared references and packages (re-running is safe) ---
foreach ($s in $services) {
    Exec { dotnet add "src/Services/$s" reference src/ServiceDefaults }
    Exec { dotnet add "src/Services/$s" package Dapr.AspNetCore }
    Exec { dotnet add "src/Services/$s" package Microsoft.AspNetCore.Authentication.JwtBearer --version $aspNetVer }
    Exec { dotnet add src/AppHost reference "src/Services/$s" }
}
Exec { dotnet add src/Gateway reference src/ServiceDefaults }
Exec { dotnet add src/Gateway package Yarp.ReverseProxy }
Exec { dotnet add src/Gateway package Microsoft.Extensions.ServiceDiscovery.Yarp }
Exec { dotnet add src/AppHost reference src/Gateway }

# --- Database client packages per service ---
Exec { dotnet add src/Services/IdentityApi package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL }
Exec { dotnet add src/Services/IdentityApi package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version $aspNetVer }
Exec { dotnet add src/Services/UnderwritingApi package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL }
Exec { dotnet add src/Services/PolicyApi package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL }
Exec { dotnet add src/Services/ProposalApi package Aspire.MongoDB.Driver }

# --- Infrastructure hosting packages in AppHost ---
Exec { dotnet add src/AppHost package Aspire.Hosting.PostgreSQL }
Exec { dotnet add src/AppHost package Aspire.Hosting.MongoDB }
Exec { dotnet add src/AppHost package Aspire.Hosting.RabbitMQ }
Exec { dotnet add src/AppHost package CommunityToolkit.Aspire.Hosting.Dapr }
Exec { dotnet add src/AppHost package Aspire.Hosting.JavaScript }   # if not found (older Aspire): use Aspire.Hosting.NodeJs
Exec { dotnet add src/AppHost package Aspire.Hosting.Dotnet }

# --- Add all projects to the solution (already-added ones are skipped with a message) ---
foreach ($p in (Get-ChildItem src -Recurse -Filter *.csproj)) {
    dotnet sln Insurance.slnx add $p.FullName | Out-Null
}

# --- Dapr components folder + Angular app ---
New-Item -ItemType Directory -Force dapr/components | Out-Null
if (-not (Test-Path "web/package.json")) {
    Exec { ng new web --routing --style=scss --skip-git --ssr=false --defaults }
}

# --- Verify ---
Exec { dotnet sln Insurance.slnx list }
Exec { dotnet build src/AppHost }

Write-Host "`nDone. Next: paste AppHost.cs, create dapr/components/pubsub.yaml, then run 'aspire run'." -ForegroundColor Green