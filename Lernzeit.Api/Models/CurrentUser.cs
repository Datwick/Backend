namespace Lernzeit.Api.Models;

/// <summary>
/// The user who is logged in, as returned by /api/me.
/// </summary>
/// <param name="Id">The object id (oid) of the user in Microsoft Entra ID.</param>
/// <param name="Name">The display name from the token.</param>
/// <param name="Email">The school e-mail address.</param>
/// <param name="Role">Student or Teacher.</param>
public record CurrentUser(string Id, string Name, string Email, string Role);