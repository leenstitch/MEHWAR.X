
using MEHWAR.Application.DTOs.Uni;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MEHWARX.Controllers.Lookups;

[ApiController]
[Route("api/v1/universities")]
public class UniversitiesController : ControllerBase
{
    private readonly IUniversityService _universityService;

    public UniversitiesController(IUniversityService universityService)
    {
        _universityService = universityService;
    }

    [HttpGet]
    public async Task<ActionResult<List<UniversityDto>>> GetAll(
        [FromQuery] int? cityId)
    {
        var universities = await _universityService.GetAllAsync(cityId);

        return Ok(universities);
    }
}
