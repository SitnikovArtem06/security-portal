using System.Text;
using SecurityPortal.Api.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace SecurityPortal.Api.Auth;

public static class AuthenticationSetup
{
    public static void AddPortalAuthentication(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        var auth = configuration.GetSection("Auth");
        var issuer = auth["Issuer"] ?? "security-portal-dev";
        var audience = auth["Audience"] ?? "security-portal-api";
        var devKey = auth["SigningKey"];
        if (environment.IsDevelopment())
        {
            if (devKey is null || Encoding.UTF8.GetByteCount(devKey) < 32)
                throw new InvalidOperationException("Auth:SigningKey must have at least 32 bytes in Development.");
            services.AddSingleton(new DevTokenIssuer(issuer, audience, devKey));
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                if (environment.IsDevelopment())
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,
                        ValidateAudience = true,
                        ValidAudience = audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(devKey!)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1),
                        NameClaimType = "name",
                        RoleClaimType = "role"
                    };
                }
                else
                {
                    options.Authority = auth["Authority"] ?? throw new InvalidOperationException("Auth:Authority is required in Production.");
                    options.Audience = audience;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        NameClaimType = "name",
                        RoleClaimType = "role"
                    };
                }
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        await ApiProblem.WriteAsync(context.HttpContext, 401, "unauthorized");
                    },
                    OnForbidden = context => ApiProblem.WriteAsync(context.HttpContext, 403, "forbidden")
                };
            });
        services.AddAuthorization();
    }
}
