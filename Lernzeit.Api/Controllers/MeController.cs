using Lernzeit.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Controllers;

[ApiController]
[Route("api/me")]
public class MeController : ControllerBase
{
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