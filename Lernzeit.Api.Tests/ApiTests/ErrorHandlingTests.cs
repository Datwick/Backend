using System.Net;
using System.Net.Http.Json;
using Lernzeit.Api.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Tests.ApiTests;

public class ErrorHandlingTests(LernzeitApiFactory factory) : IClassFixture<LernzeitApiFactory>
{
    [Fact]
    public async Task Classes_WithoutDatabase_ReturnsProblemDetailsWithTraceId()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Max.Muster@students.bs-linz2.ac.at"));
        
        var response = await client.GetAsync("/api/classes");
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.True(problem!.Extensions.ContainsKey("traceId"));
    }
    
}