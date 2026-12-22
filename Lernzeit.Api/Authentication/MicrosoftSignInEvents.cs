using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace Lernzeit.Api.Authentication;

/// <summary>
/// Decides what happens after Microsoft has sent the user back: it reads the position of the user,
/// adds the role to the session, or sends the user back to the sign-in page of the frontend.
/// </summary>
/// <param name="logger">Logs successful, denied and failed sign-ins.</param>
public class MicrosoftSignInEvents(ILogger<MicrosoftSignInEvents> logger) : OpenIdConnectEvents
{
    public const string SignInPage = "/pages/login/login.php";
    
    private const string ProfileUrl = "https://graph.microsoft.com/v1.0/me?$select=jobTitle";

    /// <summary>
    /// Runs after the ID token has been checked. Adds the role claim, or denies the sign-in
    /// if the position of the user has no role.
    /// </summary>
    /// <param name="context">The checked user and the tokens from Microsoft.</param>
    public override async Task TokenValidated(TokenValidatedContext context)
    {
        var userId = context.Principal?.FindFirst("oid")?.Value;
        if (userId is null || context.Principal?.Identity is not ClaimsIdentity identity)
        {
            context.Fail("The token has no oid claim");
            return;
        }

        var position = await ReadPositionAsync(context);
        var role = SchoolRoles.FromPosition(position);
        if (role is null)
        {
            logger.LogWarning("Sign-in denied for {UserObjectId}: no role for position {Position}", userId, position);
            context.Response.Redirect($"{SignInPage}?error=denied");
            context.HandleResponse();
            return;
        }
        identity.AddClaim(new Claim("role", role));
        logger.LogInformation("User {UserObjectId} signed in as {Role}", userId, role);
    }

    /// <summary>
    /// Runs when the sign-in fails, for example because the user cancelled it or Microsoft rejected the request.
    /// Logs the reason and sends the user back to the sign-in page.
    /// </summary>
    /// <param name="context">The reason of the failure.</param>
    /// <returns>A completed Task</returns>
    public override Task RemoteFailure(RemoteFailureContext context)
    {
        logger.LogWarning(context.Failure, "Microsoft sign-in failed");
        context.Response.Redirect($"{SignInPage}?error=failed");
        context.HandleResponse();
        return Task.CompletedTask;
    }
    
    /// <summary>
    /// Reads the position (jobTitle) of the user from Microsoft Graph.
    /// Throws an HttpRequestException if Microsoft Graph does not answer with success.
    /// </summary>
    /// <param name="context">Contains the access token for Microsoft Graph</param>
    /// <returns>The position, or null if none is set.</returns>
    private static async Task<string?> ReadPositionAsync(TokenValidatedContext context)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, ProfileUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.TokenEndpointResponse?.AccessToken);
        
        using var response = await context.Options.Backchannel.SendAsync(request, context.HttpContext.RequestAborted);
        response.EnsureSuccessStatusCode();
        
        var profile = await response.Content.ReadFromJsonAsync<JsonElement>(context.HttpContext.RequestAborted);
        return profile.TryGetProperty("jobTitle", out var jobTitle) ? jobTitle.GetString() : null;
        
    }
}