namespace Lernzeit.Api.Authentication;

public static class SchoolRoles
{
    public const string Student = "Student";
    public const string Teacher = "Teacher";

    public static string? FromEmail(string? email)
    {
        if(string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var adress = email.Trim().ToLowerInvariant();
        if (adress.EndsWith("@students.bs-linz2.ac.at"))
        {
            return Student;
        }
        
        if (adress.EndsWith("@bs-linz2.ac.at"))
        {
            return Teacher;
        }

        return null;

    }
}