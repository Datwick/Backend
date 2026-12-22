using System.Net;
using Lernzeit.Api.Tests.Helpers;
using Microsoft.AspNetCore.Hosting;

namespace Lernzeit.Api.Tests.ApiTests;

public class SwaggerTests(LernzeitApiFactory factory) : IClassFixture<LernzeitApiFactory>
{
    private HttpClient CreateClientWithSwagger() => factory.WithWebHostBuilder(builder => builder.UseSetting("Swagger:Enabled", "true")).CreateClient();

    [Theory]
    [InlineData("openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task Swagger_WhenDisabled_ReturnsUnauthorized(string path)
    {
        var response = await factory.CreateClient().GetAsync(path);
        
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OpenApiDocument_WhenEnabled_ReturnsDocumentWithBearerScheme()
    {
        var response = await CreateClientWithSwagger().GetAsync("openapi/v1.json");
        var docuement = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"/api/me\"", docuement);
        Assert.Contains("\"bearerFormat\": \"JWT\"", docuement);
    }

    [Fact]
    public async Task Me_WhenSwaggerEnabled_StillRequiresToken()
    {
        var response = await CreateClientWithSwagger().GetAsync("api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}