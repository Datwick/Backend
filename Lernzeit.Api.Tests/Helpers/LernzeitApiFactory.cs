using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Lernzeit.Api.Tests.Helpers;

/// <summary>
/// Starts the API in memory for tests. It accepts tokens from TestTokens instead of Microsoft Entra ID.
/// </summary>
public class LernzeitApiFactory : WebApplicationFactory<Program>
{
    public const string UnreachableDatabase = "Server=127.0.0.1;Port=1;Database=lernzeit;User ID=lernzeit;Password=unused;Connection Timeout=2";
    public string ConnectionString { get; init; } = UnreachableDatabase;

    /// <summary>
    /// Creates an HTTP client that sends the given token with every request.
    /// </summary>
    /// <param name="token">The token, usually from TestTokens.Create.</param>
    /// <returns>A client for the API under test.</returns>
    public HttpClient CreateClientWithToken(string token)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /// <summary>
    /// Sets the test environment, the connection string and the AzureAd values,
    /// and makes the API check tokens with the test signing key instead of Microsoft Entra ID.
    /// </summary>
    /// <param name="builder">The builder of the test web host.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", ConnectionString);
        builder.UseSetting("AzureAd:TenantId", TestTokens.TenantId);
        builder.UseSetting("AzureAd:ClientId", TestTokens.ClientId);
        builder.ConfigureTestServices(services =>
            services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = null;
                options.Configuration = new OpenIdConnectConfiguration
                {
                    Issuer = TestTokens.Issuer()
                };
                options.TokenValidationParameters.IssuerSigningKey = TestTokens.SigningKey;
            }));
    }
}