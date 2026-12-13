using System.Security.Claims;
using MEHWAR.Application.DTOs.Housing;
using MEHWAR.Application.Exceptions;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MEHWAR.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/housing")]
public class HousingManagementController : ControllerBase
{
    private readonly IHousingDraftService _service;

    public HousingManagementController(IHousingDraftService service) => _service = service;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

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
    [RequestSizeLimit(6 * 1024 * 1024)]
    public Task<IActionResult> UploadImage(int id, IFormFile file, CancellationToken ct)
        => Run(async () =>
        {
            await using var stream = file.OpenReadStream();
            var result = await _service.UploadImageAsync(
                UserId, id, stream, file.FileName, file.ContentType, file.Length, ct);
            return Ok(result);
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

    // رجوع لإكمال المسودة
    [HttpGet("{id:int}/draft")]
    public Task<IActionResult> GetDraft(int id, CancellationToken ct)
        => Run(async () => Ok(await _service.GetDraftAsync(UserId, id, ct)));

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