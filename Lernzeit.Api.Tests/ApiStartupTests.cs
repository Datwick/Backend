using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Lernzeit.Api.Tests;

public class ApiStartupTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task UnknownRoute_ReturnsNotFound()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/does-not-exist");
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}