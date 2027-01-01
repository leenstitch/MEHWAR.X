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

    [HttpPatch("{id:int}/unfeature")]
    public async Task<IActionResult> Unfeature(int id)
    {
        var result = await _service.UnfeatureAsync(id);

        if (result.StatusCode == 404)
            return NotFound(new { message = result.Message });

        return StatusCode(result.StatusCode, result);
    }
    [HttpPatch("{id:int}/hide")]
    public async Task<IActionResult> Hide(int id)
    {
        var result = await _service.HideAsync(id);

        if (result.StatusCode == 404)
            return NotFound(new { message = result.Message });

        return Ok(new
        {
            housingId = result.HousingId,
            isHiddenByAdmin = result.IsHiddenByAdmin
        });
    }
    [HttpPatch("{id:int}/unhide")]
    public async Task<IActionResult> Unhide(int id)
    {
        var result = await _service.UnhideAsync(id);

        if (result.StatusCode == 404)
            return NotFound(new { message = result.Message });

        return Ok(new
        {
            housingId = result.HousingId,
            isHiddenByAdmin = result.IsHiddenByAdmin
        });
    }
}