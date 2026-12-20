using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Lernzeit.Api.Authentication;

public static class AuthenticationSetup
{
    public static IServiceCollection AddSchoolAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        var instance = (configuration["AzureAd:Instance"] ?? "https://login.microsoftonline.com/").TrimEnd('/');
        var tenantId = configuration["AzureAd:TenantId"];
        var clientId = configuration["AzureAd:ClientId"];
    
        if(string.IsNullOrWhiteSpace(tenantId) || string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException("AzureAd:TenantId and AzureAd:ClientId must be configured.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = $"{instance}/{tenantId}/v2.0";
                options.MapInboundClaims = false;
                options.TokenValidationParameters.NameClaimType = "name";
                options.TokenValidationParameters.RoleClaimType = "role";
                options.TokenValidationParameters.ValidIssuers =
                [
                    $"{instance}/{tenantId}/v2.0",
                    $"https://sts.windows.net/{tenantId}/"
                ];
                options.TokenValidationParameters.ValidAudiences = [clientId, $"api://{clientId}"];
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var principal = context.Principal!;
                        if (principal.FindFirst("oid") is null)
                        {
                            context.Fail("The token has no oid claim");
                            return Task.CompletedTask;
                        }

                        var email = principal.FindFirst("preferred_username")?.Value ??
                                    principal.FindFirst("upn")?.Value;
                        var role = SchoolRoles.FromEmail(email);
                        if (role is not null && principal.Identity is ClaimsIdentity identity)
                        {
                            identity.AddClaim(new Claim("role", role));
                        }

                        return Task.CompletedTask;
                    }
                };
            });
        
        var schoolMembers = new AuthorizationPolicyBuilder()
            .RequireRole(SchoolRoles.Student, SchoolRoles.Teacher)
            .Build();
        services.AddAuthorizationBuilder()
            .SetDefaultPolicy(schoolMembers)
            .SetFallbackPolicy(schoolMembers);
        
        return services;
    }
}