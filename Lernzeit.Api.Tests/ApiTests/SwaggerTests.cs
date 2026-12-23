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
    [InlineData("/swagger/session.js")]
    public async Task Swagger_WhenDisabled_ReturnsUnauthorized(string path)
    {
        var response = await factory.CreateClient().GetAsync(path);
        
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OpenApiDocument_WhenEnabled_ReturnsDocumentWithBearerScheme()
    {
        var response = await CreateClientWithSwagger().GetAsync("openapi/v1.json");
        var docuemnt = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"/api/me\"", docuemnt);
        Assert.Contains("\"bearerFormat\": \"JWT\"", docuemnt);
        
    }

    [Fact]
    public async Task SwaggerUI_WhenEnabled_ReturnsPageWithSessionBar()
    {
        var client = CreateClientWithSwagger();
        var page = await client.GetStringAsync("/swagger/index.html");
        var script = await client.GetAsync("/swagger/session.js");
        
        Assert.Contains("/swagger/session.js", page);
        Assert.Equal(HttpStatusCode.OK, script.StatusCode);
        Assert.Equal("text/javascript", script.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Me_WhenSwaggerEnabled_StillRequiresToken()
    {
        var response = await CreateClientWithSwagger().GetAsync("api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}