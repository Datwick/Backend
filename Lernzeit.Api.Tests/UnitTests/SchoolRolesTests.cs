using Lernzeit.Api.Authentication;

namespace Lernzeit.Api.Tests.UnitTests;

public class SchoolRolesTests
{
    [Theory]
    [InlineData("Anna.Huber@students.bs-linz2.ac.at", SchoolRoles.Student)]
    [InlineData("ANNA.HUBER@STUDENTS.BS-LINZ2.AC.AT", SchoolRoles.Student)]
    [InlineData("Max.Lehrer@bs-linz2.ac.at", SchoolRoles.Teacher)]
    [InlineData(" max.lehrer@bs-linz2.ac.at", SchoolRoles.Teacher)]
    [InlineData("someone@gmail.com", null)]
    [InlineData("someone@evil-bs-linz2.ac.at", null)]
    [InlineData("someone@students.bs-linz2.ac.at.evil.com", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void FromEmail_ReturnExpectedRole(string? email, string? expectedRole)
    {
        Assert.Equal(expectedRole, SchoolRoles.FromEmail(email));
    }

    [Theory]
    [InlineData("Schüler*in", SchoolRoles.Student)]
    [InlineData(" schüler*in", SchoolRoles.Student)]
    [InlineData("Lehrer*in", SchoolRoles.Teacher)]
    [InlineData("LEHRER*IN", SchoolRoles.Teacher)]
    [InlineData("Sekreteriat", null)]
    [InlineData("Lehrer*in im Ruhestand", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void PromPosition_WithPosition_ReturnsExpectedRoles(string? position, string? expectedRole)
    {
        Assert.Equal(expectedRole, SchoolRoles.FromPosition(position));
    }
    
    
}