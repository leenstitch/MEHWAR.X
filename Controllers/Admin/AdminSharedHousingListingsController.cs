using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YourProject.DTOs.Admin;
using YourProject.Services.Interfaces;

namespace YourProject.Controllers.Admin;

[ApiController]
[Route("api/v1/admin/shared-housing-listings")]
[Authorize(Roles = "Admin")]
public class AdminSharedHousingListingsController : ControllerBase
{
    private readonly IAdminListingService _service;

    public AdminSharedHousingListingsController(IAdminListingService service)
    {
        _service = service;
    }

    [HttpPatch("{id:int}/feature")]
    public async Task<IActionResult> Feature(int id)
    {
        var result = await _service.SetFeaturedSharedHousingAsync(id, true);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم تمييز الإعلان", data = result });
    }

    [HttpPatch("{id:int}/unfeature")]
    public async Task<IActionResult> Unfeature(int id)
    {
        var result = await _service.SetFeaturedSharedHousingAsync(id, false);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إلغاء تمييز الإعلان", data = result });
    }

    [HttpPatch("{id:int}/hide")]
    public async Task<IActionResult> Hide(int id)
    {
        var result = await _service.SetHiddenSharedHousingAsync(id, true);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إخفاء الإعلان", data = result });
    }

    [HttpPatch("{id:int}/unhide")]
    public async Task<IActionResult> Unhide(int id)
    {
        var result = await _service.SetHiddenSharedHousingAsync(id, false);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إرجاع الإعلان", data = result });
    }
}
