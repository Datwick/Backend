using Lernzeit.Api.Models;
using Lernzeit.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lernzeit.Api.Controllers;

[ApiController]
[Route("api/classes")]
public class ClassesController(ClassRepository classRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<SchoolClass>> GetAll()
    {
        return await classRepository.GetAllAsync();
    }
}
