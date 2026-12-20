using System.Net;
using Lernzeit.Api.Tests.Helpers;

namespace Lernzeit.Api.Tests.ApiTests;

public class HealthWithoutDatabaseTests(LernzeitApiFactory factory) : IClassFixture<LernzeitApiFactory>
{
    [Fact]
    public async Task Health_WithoutDatabase_ReturnsUnhealthy()
    {
        var response = await factory.CreateClient().GetAsync("/health");
        
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", await response.Content.ReadAsStringAsync());
    }
}