using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YourProject.DTOs.Admin;
using YourProject.Services.Interfaces;

namespace YourProject.Controllers.Admin;

[ApiController]
[Route("api/v1/admin/housing-listings")]
[Authorize(Roles = "Admin")]
public class AdminHousingListingsController : ControllerBase
{
    private readonly IAdminListingService _service;

    public AdminHousingListingsController(IAdminListingService service)
    {
        _service = service;
    }

    [HttpPatch("{id:int}/feature")]
    public async Task<IActionResult> Feature(int id)
    {
        var result = await _service.SetFeaturedHousingAsync(id, true);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم تمييز الإعلان", data = result });
    }

    [HttpPatch("{id:int}/unfeature")]
    public async Task<IActionResult> Unfeature(int id)
    {
        var result = await _service.SetFeaturedHousingAsync(id, false);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إلغاء تمييز الإعلان", data = result });
    }

    [HttpPatch("{id:int}/hide")]
    public async Task<IActionResult> Hide(int id)
    {
        var result = await _service.SetHiddenHousingAsync(id, true);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إخفاء الإعلان", data = result });
    }

    [HttpPatch("{id:int}/unhide")]
    public async Task<IActionResult> Unhide(int id)
    {
        var result = await _service.SetHiddenHousingAsync(id, false);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إرجاع الإعلان", data = result });
    }

    [HttpPatch("{id:int}/verify")]
    public async Task<IActionResult> Verify(int id)
    {
        var (status, data) = await _service.VerifyHousingAsync(id);

        switch (status)
        {
            case VerifyStatus.NotFound:
                return NotFound(new { message = "الإعلان غير موجود" });

            case VerifyStatus.HiddenByAdmin:
                return BadRequest(new { message = "لا يمكن توثيق إعلان مخفي من الأدمن، قم بإرجاع الإعلان أولًا" });

            case VerifyStatus.HiddenByOwner:
                return BadRequest(new { message = "لا يمكن توثيق إعلان مخفي من صاحب السكن" });

            case VerifyStatus.AlreadyVerified:
                return Ok(new { message = "الإعلان موثّق مسبقًا", data });

            default:
                return Ok(new { message = "تم توثيق الإعلان", data });
        }
    }

    [HttpPatch("{id:int}/unverify")]
    public async Task<IActionResult> Unverify(int id)
    {
        var result = await _service.UnverifyHousingAsync(id);
        if (result == null)
            return NotFound(new { message = "الإعلان غير موجود" });

        return Ok(new { message = "تم إلغاء توثيق الإعلان", data = result });
    }
}
