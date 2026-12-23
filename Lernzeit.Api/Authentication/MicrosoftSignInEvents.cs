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
    public const string StartPage = "index.php";
    public const string SignInPage = "/pages/login/login.php";
    public const string LoginHintRequest = """{"id_token":{"login_hint": {"essential":false}}}""";
    private const string ProfileUrl = "https://graph.microsoft.com/v1.0/me?$select=jobTitle";

    /// <summary>
    /// Runs before the browser is sent to Microsoft to sign out. Asks Microsoft to return to the callback path,
    /// because this is the only adress registered in the app registration of the school.
    /// The login hint tells Microsoft which account to sign out, so the user is not asked.
    /// </summary>
    /// <param name="context">The sign-out request to Microsoft.</param>
    /// <returns>A completed task</returns>
    public override Task RedirectToIdentityProviderForSignOut(RedirectContext context)
    {
        context.ProtocolMessage.PostLogoutRedirectUri =
            $"{context.Request.Scheme}://{context.Request.Host}{context.Options.CallbackPath}";
        context.ProtocolMessage.SetParameter("logout_hint", context.HttpContext.User.FindFirst("login_hint")?.Value);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Runs before the code is exchanged for the tokens. Asks for the login hint in the ID token, which is needed for the sign-out
    /// </summary>
    /// <param name="context">The token request to Microsoft.</param>
    /// <returns>A completed task</returns>
    public override Task AuthorizationCodeReceived(AuthorizationCodeReceivedContext context)
    {
        context.TokenEndpointRequest?.SetParameter("claims", LoginHintRequest);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Runs for every request to the callback path. Microsoft returns from a sign-in with POST and
    /// from a sign-out with GET.
    /// After a sign-out, sends the user to the page choosen at the logout, or to the start of the page.
    /// </summary>
    /// <param name="context">The request from Microsoft.</param>
    /// <returns>A completed Task.</returns>
    public override Task MessageReceived(MessageReceivedContext context)
    {
        if (HttpMethods.IsGet(context.Request.Method))
        {
            context.Response.Redirect(context.Properties?.RedirectUri ?? StartPage);
            context.HandleResponse();
        }
        
        return Task.CompletedTask;
    }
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