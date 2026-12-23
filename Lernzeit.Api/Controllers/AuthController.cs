using Lernzeit.Api.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Controllers;

/// <summary>
/// Endpoints to sign in with Microsoft and to sign out again.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("/api/auth")]
public class AuthController : ControllerBase
{
    /// <summary>
    /// Starts the sign-in and sends the browser to Microsoft.
    /// </summary>
    /// <param name="returnUrl">The page to open after the sign-in. Only pages of this site are allowed, otherwise the start page is used</param>
    /// <returns>A redirect to Microsoft</returns>
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null)
    {
        return Challenge(CreateProperties(returnUrl), OpenIdConnectDefaults.AuthenticationScheme);
    }

    /// <summary>
    /// Ends the session in Lernzeit and sends the browser to Microsoft to sign out there as well.
    /// </summary>
    /// <param name="returnUrl">The page to open after the sign-out. Only pages of this site are allowed, otherwise the start page is used</param>
    /// <returns>A redirect to Microsoft</returns>
    [HttpPost("logout")]
    public IActionResult Logout(string? returnUrl = null)
    {
        return SignOut(CreateProperties(returnUrl), CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    /// <summary>
    /// Remembers which page to open after Microsoft has sent the user back.
    /// </summary>
    /// <param name="returnUrl">The wanted page, may be null</param>
    /// <returns>Properties with the wanted page, or with the start page if the wanted page is missing or not on this site.</returns>
    private AuthenticationProperties CreateProperties(string? returnUrl)
    {
        return new AuthenticationProperties { RedirectUri = Url.IsLocalUrl(returnUrl) ? returnUrl : MicrosoftSignInEvents.StartPage };
    }
}

