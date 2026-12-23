using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Lernzeit.Api.Tests.Helpers;

/// <summary>
/// Starts the API in memmory for tests. It accepts tokens from TestTokens instead of Microsoft Entra ID.
/// and sings users in with FakeMicrosoft.
/// </summary>
public class LernzeitApiFactory : WebApplicationFactory<Program>
{
    public const string UnreachableDatabase =
        "Server=127.0.0.1;Port=1;Database=lernzeit;User ID=lernzeit;Password=unused;Connection Timeout=2";
    public string ConnectionString { get; init; } = UnreachableDatabase;
    public FakeMicrosoft SignInServer { get; } = new();

    /// <summary>
    /// Creates an HTTP client that sends the given token with every request.
    /// </summary>
    /// <param name="token">The token, usually frmo TestTokens.Create.</param>
    /// <returns>A client for the API under test.</returns>
    public HttpClient CreateClientWithToken(string token)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /// <summary>
    /// Sets the test environment, the connection string and the AzureAd values,
    /// and makes the API use the test signing key and FakeMicrosoft instead of Microsoft Entra ID.
    /// </summary>
    /// <param name="builder">The builder of the test web host.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", ConnectionString);
        builder.UseSetting("AzureAd:TenantId", TestTokens.TenantId);
        builder.UseSetting("AzureAd:ClientId", TestTokens.ClientId);
        builder.UseSetting("AzureAd:ClientSecret", "test-secret");
        builder.ConfigureTestServices(services =>
        {
            services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = null;
                options.Configuration = new OpenIdConnectConfiguration
                {
                    Issuer = TestTokens.Issuer()
                };
                options.TokenValidationParameters.IssuerSigningKey = TestTokens.SigningKey;
            });
            services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.Configuration = new OpenIdConnectConfiguration
                {
                    Issuer = TestTokens.Issuer(),
                    AuthorizationEndpoint = FakeMicrosoft.AuthorizationEndpoint,
                    TokenEndpoint = FakeMicrosoft.TokenEndpoint, EndSessionEndpoint = FakeMicrosoft.EndSessionEndpoint
                };
                options.TokenValidationParameters.IssuerSigningKey = TestTokens.SigningKey;
                options.BackchannelHttpHandler = SignInServer;
            });
        });
    }
}