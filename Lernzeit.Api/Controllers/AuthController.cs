using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Controllers;

/// <summary>
/// Endpoints for sign in with Microsoft and to sign out again.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("/api/auth")]
public class AuthController : ControllerBase
{
    private const string StartPage = "/index.php";

    /// <summary>
    /// Starts the sign-in and sends the browser to Microsoft.
    /// </summary>
    /// <param name="returnUrl">The Page to open after the sign-in. Only pages of this site are allowed, otherwise the start page is used.</param>
    /// <returns>A redirect to Microsoft.</returns>
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null)
    {
        var properties = new AuthenticationProperties
        {
            RedirectUri = Url.IsLocalUrl(returnUrl) ? returnUrl : StartPage
        };
        
        return Challenge(properties, OpenIdConnectDefaults.AuthenticationScheme);
    }

    /// <summary>
    /// Ends the session in Lernzeit. The user stays signed in at Microsoft
    /// </summary>
    /// <returns>A redirect to the start page.</returns>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var properties = new AuthenticationProperties { RedirectUri = StartPage };
        return SignOut(properties, CookieAuthenticationDefaults.AuthenticationScheme);
    }
    
}