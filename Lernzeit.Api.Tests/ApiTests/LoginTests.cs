using System.Net;
using System.Net.Http.Json;
using Lernzeit.Api.Models;
using Lernzeit.Api.Tests.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Time.Testing;

namespace Lernzeit.Api.Tests.ApiTests;

public class LoginTests : IDisposable
{
    private readonly LernzeitApiFactory _factory = new();
    private readonly FakeTimeProvider _time = new(DateTimeOffset.UtcNow);
    private readonly HttpClient _client;

    public LoginTests()
    {
        _client = _factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        
            services.AddSingleton<TimeProvider>(_time))).CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
       
    }
    
    public void Dispose() => _factory.Dispose();

    private async Task<Dictionary<string, string>> StartLoginAsync(string path = "/api/auth/login")
    {
        var response = await _client.GetAsync(path);
        var location = response.Headers.Location!;
        
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(FakeMicrosoft.AuthorizationEndpoint, location.GetLeftPart(UriPartial.Path));

        return QueryHelpers.ParseQuery(location.Query)
            .ToDictionary(entry => entry.Key, entry => entry.Value.ToString());
    }

    private async Task<Dictionary<string, string>> StartLogoutAsync(string path = "/api/auth/logout")
    {
        var response = await _client.PostAsync(path, null);
        var location = response.Headers.Location!;
        
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(FakeMicrosoft.EndSessionEndpoint, location.GetLeftPart(UriPartial.Path));
        
        return QueryHelpers.ParseQuery(location.Query).ToDictionary(entry => entry.Key, entry => entry.Value.ToString());
    }
    
    private Task<HttpResponseMessage> ReturnFromMicrosoftAsync(string state) => _client.PostAsync("/callback.php",
        new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = "code-from-microsoft",
                ["state"] = state
            }
        ));

    private async Task<HttpResponseMessage> SignInAsync(string path = "/api/auth/login")
    {
        var request = await StartLoginAsync(path);
        _factory.SignInServer.Nonce = request["nonce"];
        return await ReturnFromMicrosoftAsync(request["state"]);
    }

    private async Task<HttpStatusCode> GetMeStatusAsync() => (await _client.GetAsync("/api/me")).StatusCode;

    [Fact]
    public async Task Login_RedirectsToMicrosoftWithRegisteredCallBack()
    {
        var request = await StartLoginAsync();
        
        Assert.Equal("https://localhost/callback.php", request["redirect_uri"]);
        Assert.Equal(TestTokens.ClientId, request["client_id"]);
        Assert.Equal("code", request["response_type"]);
        Assert.Equal("form_post", request["response_mode"]);
        Assert.Equal("S256", request["code_challenge_method"]);
        Assert.Equal("openid profile User.Read", request["scope"]);
        Assert.Equal("select_account", request["prompt"]);
        Assert.Equal("""{"id_token":{"login_hint":{"essential":false}}}""", request["claims"]);
    }

    [Theory]
    [InlineData("Schüler*in", "Student")]
    [InlineData("Lehrkraft", "Teacher")]
    public async Task Login_WithKnownPosition_StartsSessionWithRole(string position, string expectedRole)
    {
        _factory.SignInServer.Position = position;

        var response = await SignInAsync();
        var user = await _client.GetFromJsonAsync<CurrentUser>("/api/me");
        
        Assert.Equal("/index.php", response.Headers.Location?.OriginalString);
        Assert.Equal(TestTokens.UserId, user!.Id);
        Assert.Equal("Anna.Huber@students.bs-linz2.ac.at", user.Email);
        Assert.Equal(expectedRole, user.Role);
        Assert.Contains("client_secret=test-secret", _factory.SignInServer.LastTokenRequest);
        Assert.Contains("code_verifier=", _factory.SignInServer.LastTokenRequest);
        Assert.Contains("login_hint", _factory.SignInServer.LastTokenRequest);
        
    }

    [Fact]
    public async Task Login_WhenSuccessful_SetsProtectedCookieWithoutTokens()
    {
        var response = await SignInAsync();
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"),
            value => value.StartsWith("lernzeit-session="));
        
        Assert.Contains("httponly", cookie);
        Assert.Contains("secure", cookie);
        Assert.Contains("samesite=lax", cookie);
        Assert.DoesNotContain("expires", cookie);
        Assert.True(cookie.Length < 4000, $"The cookie has {cookie.Length} characters");
    }

    [Theory]
    [InlineData("Sekretariat")]
    [InlineData(null)]
    public async Task Login_WithoutKnownPosition_IsDenied(string? position)
    {
        _factory.SignInServer.Position = position;
        
        var response = await SignInAsync();
        Assert.Equal("/pages/login/login.php?error=denied", response.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }

    [Fact]
    public async Task Login_WhenGraphIsDown_Fails()
    {
        _factory.SignInServer.GraphIsDown = true;

        var response = await SignInAsync();
        
        Assert.Equal("/pages/login/login.php?error=failed", response.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }

    [Fact]
    public async Task Login_WithoutUserId_Fails()
    {
        _factory.SignInServer.UserId = null;
        
        var response = await SignInAsync();
        Assert.Equal("/pages/login/login.php?error=failed", response.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }
    
    [Fact]
    public async Task Callback_WithForeignState_Fails()
    {
        await StartLoginAsync();

        var response = await ReturnFromMicrosoftAsync("state-of-somebody-else");
        
        Assert.Equal("/pages/login/login.php?error=failed", response.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }
    
    [Fact]
    public async Task Callback_WithWrongNonce_Fails()
    {
        var request = await StartLoginAsync();
        _factory.SignInServer.Nonce = "nonce-of-another-sign-in";
        
        var response = await ReturnFromMicrosoftAsync(request["state"]);
        
        Assert.Equal("/pages/login/login.php?error=failed", response.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }

    [Fact]
    public async Task Callback_OpenedDirectly_ReturnsToSignInPage()
    {
        var response = await _client.GetAsync("/callback.php");
    
        Assert.Equal("/index.php", response.Headers.Location!.OriginalString);
    }

    [Theory]
    [InlineData("/swagger/index.html", "/swagger/index.html")]
    [InlineData("https://evil.example/", "/index.php")]
    [InlineData("//evil.example/", "/index.php")]
    [InlineData("/\\evil.example/", "/index.php")]
    public async Task Login_WithReturnedUrl_OnlyReturnsToThisSite(string returnUrl, string expectedLocation)
    {
        var response = await SignInAsync($"/api/auth/login?returnUrl={Uri.EscapeDataString(returnUrl)}");
        Assert.Equal(expectedLocation, response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task Session_WithoutRequests_EndsAfterLifetime()
    {
        await SignInAsync();
        
        _time.Advance(TimeSpan.FromMinutes(14));
        Assert.Equal(HttpStatusCode.OK, await GetMeStatusAsync());
        
        _time.Advance(TimeSpan.FromMinutes(16));
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }

    [Fact]
    public async Task Session_WithRegularRequests_StaysAlive()
    {
        await SignInAsync();

        for (var minute = 0; minute < 120; minute += 5)
        {
            _time.Advance(TimeSpan.FromMinutes(5));
            Assert.Equal(HttpStatusCode.OK, await GetMeStatusAsync());
        }
        
    }

    [Fact]
    public async Task Logout_WithSession_EndsSession()
    {
        await SignInAsync();

        var request = await StartLogoutAsync();
        
        Assert.Equal("https://localhost/callback.php", request["post_logout_redirect_uri"]);
        Assert.Equal("hint-of-anna", request["logout_hint"]);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetMeStatusAsync());
    }

    [Fact]
    public async Task Logout_WithoutLoginHint_StillSignoutAtMicrosoft()
    {
        _factory.SignInServer.LoginHint = null;
        await SignInAsync();
        
        var request = await StartLogoutAsync();
        
        Assert.DoesNotContain("logout_hint", request.Keys);
    }

    [Theory]
    [InlineData("/api/auth/logout", "/index.php")]
    [InlineData("/api/auth/logout?returnUrl=/swagger/index.html", "/swagger/index.html")]
    [InlineData("/api/auth/logout?returnUrl=https://evil.example", "/index.php")]
    public async Task Logout_AfterReturnFromMicrosoft_OpeonsPageofThisSite(string path, string expectedLocation)
    {
        var request = await StartLogoutAsync(path);
        
        var response = await _client.GetAsync($"/callback.php?state={Uri.EscapeDataString(request["state"])}");
        
        Assert.Equal(expectedLocation, response.Headers.Location!.OriginalString);
    }
    
    
    
    
}