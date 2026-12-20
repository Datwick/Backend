using Lernzeit.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Controllers;

/// <summary>
/// Endpoint for the user who is logged in.
/// </summary>
[ApiController]
[Route("api/me")]
public class MeController : ControllerBase
{
    /// <summary>
    /// Returns the logged-in user from the claims of the token.
    /// </summary>
    /// <returns>Id, name, e-mail address and role of the user.</returns>
    [HttpGet]
    public CurrentUser Get()
    {
        return new CurrentUser(
            User.FindFirst("oid")!.Value,
            User.FindFirst("name")?.Value ?? "",
            User.FindFirst("preferred_username")?.Value ?? User.FindFirst("upn")?.Value ?? "",
            User.FindFirst("role")!.Value);
    }
}