using System.Security.Claims;
using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.Home;

using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MEHWAR.API.Controllers;

[ApiController]
[Route("api/v1/housing")]
public class HousingController : ControllerBase
{
    private readonly IHousingService _housingService;
    private readonly IHousingBrowseService _browseService;

    public HousingController(IHousingService housingService, IHousingBrowseService browseService)
    {
        _housingService = housingService;
        _browseService = browseService;
    }

    // null إذا الزائر مش مسجل دخول
    private int? CurrentUserId =>
        int.TryParse(User.FindFirstValue("sub"), out var id) ? id : null;

    // GET api/v1/housing/featured?take=8
    [HttpGet("featured")]
    public async Task<ActionResult<List<FeaturedHousingDto>>> GetFeatured(
        [FromQuery] int take = 8, CancellationToken ct = default)
=> Ok(await _housingService.GetFeaturedAsync(Math.Clamp(take, 1, 24), CurrentUserId != null, ct));
    // GET api/v1/housing?universityId=1&minPrice=300&maxPrice=1500&page=1&pageSize=12
    // عام، بس لو الفرونت بعت الـ token بيرجع IsOwner صح
    [HttpGet]
    public async Task<ActionResult<PagedResult<HousingListItemDto>>> GetAll(
        [FromQuery] HousingFilterRequest filter, CancellationToken ct)
        => Ok(await _browseService.GetAllAsync(filter, CurrentUserId, ct));

    // GET api/v1/housing/mine  (سكنات المستخدم: ظاهرة + مخفية)
    [Authorize]
    [HttpGet("mine")]
    public async Task<ActionResult<List<HousingListItemDto>>> GetMine(CancellationToken ct)
        => Ok(await _browseService.GetMineAsync(CurrentUserId!.Value, ct));

    // GET api/v1/housing/9  (صفحة التفاصيل)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<HousingFullDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _browseService.GetByIdAsync(id, CurrentUserId, ct);
        return result is null ? NotFound() : Ok(result);
    }
}