using System.Net;
using Lernzeit.Api.Tests.Helpers;

namespace Lernzeit.Api.Tests.ApiTests;

public class ApiStartupTests(LernzeitApiFactory factory) : IClassFixture<LernzeitApiFactory>
{
    [Fact]
    public async Task UnknownRoute_WithToken_ReturnsNotFound()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at"));
        var response = await client.GetAsync("/does-not-exist");
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}