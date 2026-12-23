namespace Lernzeit.Api.Authentication;

/// <summary>
/// The roles of the API and how they follow from the position in Microsoft Entra ID or the school e-mail address.
/// </summary>
public static class SchoolRoles
{
    public const string Student = "Student";
    public const string Teacher = "Teacher";

    /// <summary>
    /// Determines the role from a school e-mail address.
    /// </summary>
    /// <param name="email">The e-mail address from the token, may be null.</param>
    /// <returns>Student for @students.bs-linz2.ac.at, Teacher for @bs-linz2.ac.at, otherwise null.</returns>
    public static string? FromEmail(string? email)
    {
        if(string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var address = email.Trim().ToLowerInvariant();
        if (address.EndsWith("@students.bs-linz2.ac.at"))
        {
            return Student;
        }
        
        if (address.EndsWith("@bs-linz2.ac.at"))
        {
            return Teacher;
        }

        return null;

    }
    
    /// <summary>
    /// Determines the role from the position (jobTitle) of the user in Microsoft Entra ID.
    /// </summary>
    /// <param name="position">The position from Microsoft Graph, may be null.</param>
    /// <returns>Student for "Schüler*in", Teacher for "Lehrkraft", otherwise null.</returns>
    public static string? FromPosition(string? position)
    {
        switch (position?.Trim().ToLowerInvariant())
        {
            case "schüler*in":
                return Student;
            case "lehrkraft":
                return Teacher;
            default:
                return null;
        }
    }
}