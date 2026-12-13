
using MEHWAR.Application.DTOs.City;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MEHWARX.Controllers.Lookups;

[ApiController]
[Route("api/v1/cities")]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CityDto>>> GetAll()
    {
        var cities = await _cityService.GetAllAsync();

        return Ok(cities);
    }
}
