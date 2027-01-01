using MEHWAR.Application.DTOs.Demand;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace MEHWARX.Controllers;

[ApiController]
[Authorize(Roles = "HousingOwner")]
[Route("api/v1/housing")]
public class DemandController(IDemandService service, IMemoryCache cache) : ControllerBase
{
    [HttpGet("demand")]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var ownerId)) return Unauthorized();

        // كاش ساعة لكل مالك عشان ما ننادي Gemini مع كل فتحة صفحة
        var report = await cache.GetOrCreateAsync($"demand:{ownerId}", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
            return service.GetForOwnerAsync(ownerId, ct);
        });

        return Ok(report ?? new List<CityDemandDto>());
    }
}