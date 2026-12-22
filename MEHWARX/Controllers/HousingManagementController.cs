using System.Security.Claims;
using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Exceptions;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MEHWAR.API.Controllers;

[ApiController]
[Authorize(Roles = "HousingOwner")]
[Route("api/v1/housing")]
public class HousingManagementController : ControllerBase
{
    private readonly IHousingDraftService _service;

    public HousingManagementController(IHousingDraftService service) => _service = service;

    private int UserId => int.Parse(User.FindFirstValue("sub")!);

    // المرحلة 1: ينشئ المسودة
    [HttpPost]
    public Task<IActionResult> Create([FromBody] SaveBasicsRequest req, CancellationToken ct)
        => Run(async () =>
        {
            var result = await _service.CreateAsync(UserId, req, ct);
            return CreatedAtAction(nameof(GetDraft), new { id = result.HousingId }, result);
        });

    [HttpPut("{id:int}/basics")]
    public Task<IActionResult> UpdateBasics(int id, [FromBody] SaveBasicsRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.UpdateBasicsAsync(UserId, id, req, ct)));

    // المرحلة 2
    [HttpPut("{id:int}/building")]
    public Task<IActionResult> SaveBuilding(int id, [FromBody] SaveBuildingRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.SaveBuildingAsync(UserId, id, req, ct)));

    // المرحلة 3 (بتبعت كل الغرف مرة وحدة)
    [HttpPut("{id:int}/rooms")]
    public Task<IActionResult> SaveRooms(int id, [FromBody] SaveRoomsRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.SaveRoomsAsync(UserId, id, req, ct)));

    // المرحلة 4
    [HttpPut("{id:int}/amenities")]
    public Task<IActionResult> SaveAmenities(int id, [FromBody] SaveAmenitiesRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.SaveAmenitiesAsync(UserId, id, req, ct)));

    // المرحلة 5
    [HttpPut("{id:int}/contact")]
    public Task<IActionResult> SaveContact(int id, [FromBody] SaveContactRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.SaveContactAsync(UserId, id, req, ct)));

    [HttpPost("{id:int}/images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(64 * 1024 * 1024)]
    public Task<IActionResult> UploadImages(int id, [FromForm] List<IFormFile> files, CancellationToken ct)
    => Run(async () =>
    {
        var inputs = new List<ImageUploadInput>();
        try
        {
            foreach (var f in files)
                inputs.Add(new ImageUploadInput(f.OpenReadStream(), f.FileName, f.ContentType, f.Length));

            return Ok(await _service.UploadImagesAsync(UserId, id, inputs, ct));
        }
        finally
        {
            foreach (var i in inputs) await i.Stream.DisposeAsync();
        }
    });

    [HttpDelete("{id:int}/images/{imageId:int}")]
    public Task<IActionResult> DeleteImage(int id, int imageId, CancellationToken ct)
        => Run(async () => Ok(await _service.DeleteImageAsync(UserId, id, imageId, ct)));

    [HttpPut("{id:int}/images/order")]
    public Task<IActionResult> ReorderImages(int id, [FromBody] ReorderImagesRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.ReorderImagesAsync(UserId, id, req, ct)));

    // انشر الإعلان
    [HttpPost("{id:int}/submit")]
    public Task<IActionResult> Submit(int id, CancellationToken ct)
        => Run(async () => Ok(await _service.SubmitAsync(UserId, id, ct)));

    // رجوع لإكمال مسودة معينة
    [HttpGet("{id:int}/draft")]
    public Task<IActionResult> GetDraft(int id, CancellationToken ct)
        => Run(async () => Ok(await _service.GetDraftAsync(UserId, id, ct)));

    // آخر مسودة للمستخدم (للاستكمال بعد انقطاع). 204 إذا ما في مسودة.
    [HttpGet("drafts/current")]
    public Task<IActionResult> GetCurrentDraft(CancellationToken ct)
        => Run(async () =>
        {
            var draft = await _service.GetCurrentDraftAsync(UserId, ct);
            return draft is null ? NoContent() : Ok(draft);
        });

    // تحديث الأماكن المتاحة بغرفة (مسموح حتى لو الإعلان موثق)
    [HttpPut("{id:int}/rooms/{roomId:int}/availability")]
    public Task<IActionResult> UpdateRoomAvailability(
        int id, int roomId, [FromBody] UpdateRoomAvailabilityRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.UpdateRoomAvailabilityAsync(UserId, id, roomId, req, ct)));

    // إخفاء أو إظهار الإعلان (لصاحب السكن)
    [HttpPatch("{id:int}/visibility")]
    public Task<IActionResult> SetVisibility(
        int id, [FromBody] SetVisibilityRequest req, CancellationToken ct)
        => Run(async () => Ok(await _service.SetVisibilityAsync(UserId, id, req.IsVisible, ct)));
    // ---------- معالجة الأخطاء ----------
    private async Task<IActionResult> Run(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (HousingDraftException ex)
        {
            if (ex.Errors is not null)
            {
                return new ObjectResult(new ValidationProblemDetails(ex.Errors)
                {
                    Title = ex.Message,
                    Status = ex.StatusCode
                })
                { StatusCode = ex.StatusCode };
            }

            return Problem(detail: ex.Message, statusCode: ex.StatusCode);
        }
    }
}