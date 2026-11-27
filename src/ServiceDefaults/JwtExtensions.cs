using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Extensions.Hosting;

public static class JwtExtensions
{
    public const string Issuer = "insurance";
    public const string Audience = "insurance";

    public static IHostApplicationBuilder AddJwtAuth(this IHostApplicationBuilder builder)
    {
        var key = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Missing configuration Jwt:Key");

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = Issuer,
                    ValidAudience = Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    NameClaimType = "sub",
                    RoleClaimType = "role",
                };
            });
        builder.Services.AddAuthorization();
        return builder;
    }
}