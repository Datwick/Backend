using Lernzeit.Api.Models;
using Lernzeit.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Controllers;

/// <summary>
/// Endpoints for school classes.
/// </summary>
/// <param name="classRepository">Reads the classes from the database.</param>
[ApiController]
[Route("api/classes")]
public class ClassesController(ClassRepository classRepository) : ControllerBase
{
    /// <summary>
    /// Returns all classes ordered by name.
    /// </summary>
    /// <returns>The classes, or an empty list if there are none.</returns>
    [HttpGet]
    public async Task<IEnumerable<SchoolClass>> GetAll()
    {
        return await classRepository.GetAllAsync();
    }
}
