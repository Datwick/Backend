namespace Lernzeit.Api.Models;

/// <summary>
/// A school class from the class table.
/// </summary>
public class SchoolClass
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int Grade { get; set; }
}