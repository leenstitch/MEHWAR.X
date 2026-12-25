using MEHWARX_SAYAAF.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MEHWARX_SAYAAF.Controllers;

[ApiController]
[Route("api/v1/admin/housing-listings")]
[Authorize(Roles = "Admin")]
public class AdminHousingListingsController : ControllerBase
{
    private readonly IAdminHousingListingService _service;

    public AdminHousingListingsController(IAdminHousingListingService service) =>
        _service = service;

    [HttpPatch("{id:int}/feature")]
    public async Task<IActionResult> Feature(int id)
    {
        var result = await _service.FeatureAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}