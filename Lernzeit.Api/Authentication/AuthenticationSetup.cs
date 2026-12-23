using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;

namespace Lernzeit.Api.Authentication;

/// <summary>
/// Sets up the login with Microsoft Entra ID, the session cookie and the access rules of the API.
/// </summary>
public static class AuthenticationSetup
{
    public const string SessionCookieName = "lernzeit-session";
    
    private const string CookieOrBearerScheme = "CookieOrBearer";

    private static readonly TimeSpan SessionLifeTime = TimeSpan.FromMinutes(15);

    /// <summary>
    /// Registers the sign-in with the school tenant, the session cookie, and the check of bearer token.
    /// Requests with a bearer token are checked by the token, all others by the session cookie.
    /// Every endpoint then requires the role Student or Teacher, unless it allows anonymous access.
    /// Throws an ArgumentException of AzureAd:TenantId and AzureAd:ClientId is missing.
    /// </summary>
    /// <param name="services">The services of the application.</param>
    /// <param name="configuration">The configuration with the AzureAd section.</param>
    /// <returns>the same services, so further calls can be chained.</returns>
    /// <exception cref="ArgumentException"></exception>
    public static IServiceCollection AddSchoolAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        var instance = (configuration["AzureAd:Instance"] ?? "https://login.microsoftonline.com/").TrimEnd('/');
        var tenantId = configuration["AzureAd:TenantId"];
        var clientId = configuration["AzureAd:ClientId"];
        
        if(string.IsNullOrWhiteSpace(tenantId) || string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException("AzureAd:TenantId and AzureAd:ClientId must be configured");
        }
        
        var authority = $"{instance}/{tenantId}/v2.0";

        services.AddScoped<MicrosoftSignInEvents>();
        services.AddAuthentication(CookieOrBearerScheme)
            .AddPolicyScheme(CookieOrBearerScheme, null, options =>
                options.ForwardDefaultSelector = context =>
                    HasBearerToken(context.Request)
                        ? JwtBearerDefaults.AuthenticationScheme
                        : CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(ConfigureSessionCookie)
            .AddOpenIdConnect(options =>
                ConfigureMicrosoftSignIn(options, authority, clientId, configuration["AzureAd:ClientSecret"]))
            .AddJwtBearer(options => ConfigureBearerToken(options, authority, tenantId, clientId));
        
        AddSessionKeys(services, configuration["DataProtection:KeysPath"]);
        
        var schoolMembers = new AuthorizationPolicyBuilder()
            .RequireRole(SchoolRoles.Student, SchoolRoles.Teacher).Build();

        services.AddAuthorizationBuilder().SetDefaultPolicy(schoolMembers).SetFallbackPolicy(schoolMembers);
        
        return services;
    }

    /// <summary>
    /// Checks whether the request brings a bearer token.
    /// </summary>
    /// <param name="request">The request to check.</param>
    /// <returns>True if the Authorization header contains a bearer token.</returns>
    private static bool HasBearerToken(HttpRequest request)
    {
        return request.Headers.Authorization.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase);
    }
    
    /// <summary>
    /// Sets up the session cookie. Every request in the second half of its lifetime renews it.
    /// Without a valid session the API answers with 401 or 403 instead of a redirect.
    /// </summary>
    /// <param name="options">The options of the session cookie.</param>
    private static void ConfigureSessionCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = SessionCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = SessionLifeTime;
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    }

    /// <summary>
    /// Sets up the sign-in at Microsoft. The callback path must stay /callback.php, because the adress is currently registred in the app registration of the school.
    /// </summary>
    /// <param name="options">The optins of the sign-in</param>
    /// <param name="authority">The adress of the sign-in.</param>
    /// <param name="clientId">The client id of the app registration.</param>
    /// <param name="clientSecret">The client secret. If it is missing, the API runs, but every sign-in fails.</param>
    private static void ConfigureMicrosoftSignIn(OpenIdConnectOptions options, string authority, string clientId,
        string? clientSecret)
    {
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.Authority = authority;
        options.ClientId = clientId;
        options.ClientSecret = clientSecret;
        options.ResponseType = "code";
        options.Prompt = "select_account";
        options.AdditionalAuthorizationParameters.Add("claims", MicrosoftSignInEvents.LoginHintRequest);
        options.CallbackPath = "/callback.php";
        options.Scope.Add("User.Read");
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "name";
        options.TokenValidationParameters.RoleClaimType = "role";
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.EventsType = typeof(MicrosoftSignInEvents);
    }

    /// <summary>
    /// Sets up the check of bearer tokens for tests and local development.
    /// Adds a role claim based on the email-domain and logs the reason when a token is rejected.
    /// </summary>
    /// <param name="options">The options of the token check.</param>
    /// <param name="authority">The adress of the schools tenant at Microsoft.</param>
    /// <param name="tenantId">The id of the schools tenant.</param>
    /// <param name="clientId">The client id of the app registration.</param>
    private static void ConfigureBearerToken(JwtBearerOptions options, string authority, string tenantId,
        string clientId)
    {
        options.Authority = authority;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "name";
        options.TokenValidationParameters.RoleClaimType = "role";
        options.TokenValidationParameters.ValidIssuers = [authority, $"https://sts.windows.net/{tenantId}/"];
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

                var email = principal.FindFirst("preferred_username")?.Value ?? principal.FindFirst("upn")?.Value;
                var role = SchoolRoles.FromEmail(email);
                if (role is not null && principal.Identity is ClaimsIdentity identity)
                {
                    identity.AddClaim(new Claim("role", role));
                }

                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                if (context.AuthenticateFailure is not null)
                {
                    var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                        .CreateLogger(typeof(AuthenticationSetup));
                    logger.LogWarning("Token rejected: {Reason}", context.AuthenticateFailure.Message);
                }

                return Task.CompletedTask;
            }
        };
    }

    /// <summary>
    /// Stores the keys that encrypt the session cookie in a folder, so sessions survive a new container.
    /// Without a folder, ASP.Net Core uses its default location.
    /// </summary>
    /// <param name="services">The services of the application.</param>
    /// <param name="keysPath">The folder for the keys may be null.</param>
    private static void AddSessionKeys(IServiceCollection services, string? keysPath)
    {
        var dataProtection = services.AddDataProtection().SetApplicationName("Lernzeit");
        if (!string.IsNullOrWhiteSpace(keysPath))
        {
            dataProtection.PersistKeysToFileSystem(new DirectoryInfo(keysPath));
        }
    }
    
}