using System.Net;
using System.Net.Http.Json;

namespace Lernzeit.Api.Tests.Helpers;

/// <summary>
/// Answers the requests the API sends to Microsoft during the sign-in: the token request and the profile request.
/// </summary>
public class FakeMicrosoft : HttpMessageHandler
{
    public const string AuthorizationEndpoint = "https://login.microsoftonline.com/authorize";
    public const string TokenEndpoint = "https://login.microsoftonline.com/token";
    public const string EndSessionEndpoint = "https://login.microsoftonline.com/logout";
    
    private const string AccessToken = "graph-access-token";

    public string? Position { get; set; } = "Schüler*in";
    public string? UserId { get; set; } = TestTokens.UserId;
    public string? Nonce { get; set; }
    public string? LoginHint { get; set; } = "hint-of-anna";
    public bool GraphIsDown { get; set; }
    public string? LastTokenRequest { get; private set; }

    /// <summary>
    /// Returns an ID token for the token endpoint and the position for the profile endpoint.
    /// </summary>
    /// <param name="request">The request of the API.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The answer Microsoft would give, or 404 for any other address.</returns>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.RequestUri!.ToString() == TokenEndpoint)
        {
            LastTokenRequest = await request.Content!.ReadAsStringAsync(cancellationToken);
            return Json(new
            {
                token_type = "Bearer",
                expires_in = 3600,
                access_token = AccessToken,
                id_token = TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at", userId: UserId, nonce: Nonce, loginHint: LoginHint)

            });
        }

        if (request.RequestUri.Host == "graph.microsoft.com" && request.Headers.Authorization?.Parameter == AccessToken)
        {
            return GraphIsDown ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) : Json(new { jobTitle = Position });
        }
        
        return new HttpResponseMessage(HttpStatusCode.NotFound);
    }

    /// <summary>
    /// Build a successful JSON answer.
    /// </summary>
    /// <param name="body">The content of the answer.</param>
    /// <returns>The answer with status 200.</returns>
    private static HttpResponseMessage Json(object body)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(body) 
        };
    }
    
}