using System.Net;
using System.Net.Http.Json;
using Lernzeit.Api.Models;
using Lernzeit.Api.Tests.Helpers;

namespace Lernzeit.Api.Tests.ApiTests;

public class AuthTests(LernzeitApiFactory factory) : IClassFixture<LernzeitApiFactory>
{
    [Theory]
    [InlineData("/api/me")]
    [InlineData("/api/classes")]
    [InlineData("/does-not-exist")]
    public async Task Request_WithoutToken_ReturnsUnauthorized(string path)
    {
        var response = await factory.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithStudentToken_ReturnsStudent()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at"));
        var user = await client.GetFromJsonAsync<CurrentUser>("/api/me");

        Assert.Equal(TestTokens.UserId, user!.Id);
        Assert.Equal("Anna.Huber@students.bs-linz2.ac.at", user.Email);
        Assert.Equal("Student", user.Role);
    }

    [Fact]
    public async Task Me_WithTeacherToken_ReturnsTeacher()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Max.Lehrer@bs-linz2.ac.at"));
        var user = await client.GetFromJsonAsync<CurrentUser>("/api/me");
        
        Assert.Equal("Teacher", user!.Role);
    }

    [Fact]
    public async Task Me_WithOtherDomain_ReturnsForbidden()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("someone@gmail.com"));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithForeignTenant_ReturnsUnauthorized()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at", tenantId: "99999999-9999-9999-9999-999999999999"));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task Me_WithOtherAudience_ReturnsUnauthorized()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at", audience: "another-app"));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task Me_WithExpiredToken_ReturnsUnauthorized()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at", expires: DateTime.UtcNow.AddHours(-1)));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task Me_WithoutUserId_ReturnsUnauthorized()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at", userId: null));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithApiAudience_IsAccepted()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at",
            audience: $"api://{TestTokens.ClientId}"));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}