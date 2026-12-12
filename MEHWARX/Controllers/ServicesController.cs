using MEHWAR.Application.DTOs.Home;

using MEHWAR.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MEHWAR.API.Controllers;

[ApiController]
[Route("api/v1/services")]
public class ServicesController : ControllerBase
{
    private readonly IServiceListingService _serviceListingService;

    public ServicesController(IServiceListingService serviceListingService)
        => _serviceListingService = serviceListingService;

    // GET api/services/featured?categoryId=3&take=8
    [HttpGet("featured")]
    public async Task<ActionResult<List<FeaturedServiceDto>>> GetFeatured(
        [FromQuery] int? categoryId, [FromQuery] int take = 8, CancellationToken ct = default)
        => Ok(await _serviceListingService.GetFeaturedAsync(categoryId, Math.Clamp(take, 1, 24), ct));

    // GET api/services/categories
    [HttpGet("categories")]
    public async Task<ActionResult<List<ServiceCategoryDto>>> GetCategories(
        CancellationToken ct = default)
        => Ok(await _serviceListingService.GetCategoriesAsync(ct));
}
