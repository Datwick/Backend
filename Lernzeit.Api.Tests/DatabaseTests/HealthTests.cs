using System.Net;

namespace Lernzeit.Api.Tests.DatabaseTests;

[Collection(DatabaseCollection.Name)]
public class HealthTests(DatabaseFixture database) : DatabaseTestBase(database)
{
    [Fact]
    public async Task Health_WithDatabase_ReturnsHealthy()
    {
        var response = await Factory.CreateClient().GetAsync("/health");
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}