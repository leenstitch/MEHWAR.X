using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MEHWAR.API.Controllers;

[ApiController]
[Route("api/v1/housing")]
public class HousingController : ControllerBase
{
    private readonly IHousingService _housingService;

    public HousingController(IHousingService housingService)
        => _housingService = housingService;

    // GET api/housing/featured?take=8
    [HttpGet("featured")]
    public async Task<ActionResult<List<FeaturedHousingDto>>> GetFeatured(
        [FromQuery] int take = 8, CancellationToken ct = default)
        => Ok(await _housingService.GetFeaturedAsync(Math.Clamp(take, 1, 24), ct));
}