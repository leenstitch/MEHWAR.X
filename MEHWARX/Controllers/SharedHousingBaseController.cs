using MEHWAR.Application.DTOs.SharedHousing;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MEHWAR.Application.DTOs.Common;
namespace MEHWARX.Controllers
{
    public abstract class SharedHousingBaseController : ControllerBase
    {
        protected int? CurrentUserId =>
       int.TryParse(User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
           ? id
           : null;
        protected ActionResult Error<T>(ServiceResult<T> r) => Problem(detail: r.Message, statusCode: r.Error switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status400BadRequest
        });

        protected ActionResult Empty(ServiceResult<bool> r) => r.Error == ErrorType.None ? NoContent() : Error(r);
    }

    [ApiController]
    [Route("api/v1/shared-housing")]
    public class SharedHousingController(ISharedHousingService service) : SharedHousingBaseController
    {
        [HttpGet, AllowAnonymous]
        public async Task<ActionResult<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>>> GetAll(
            [FromQuery] SharedHousingQuery query, CancellationToken ct)
            => Ok(await service.GetPublicAsync(query, CurrentUserId, ct));

        [HttpGet("mine")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>>> GetMine(
            [FromQuery] SharedHousingQuery query, CancellationToken ct)
        {
            if (CurrentUserId is not { } userId) return Unauthorized();
            return Ok(await service.GetMineAsync(query, userId, ct));
        }

        [HttpGet("{id:int}"), AllowAnonymous]
        public async Task<ActionResult<SharedHousingDetails>> GetById(int id, CancellationToken ct)
        {
            var r = await service.GetByIdAsync(id, CurrentUserId, User.IsInRole("Admin"), ct);
            return r.Error == ErrorType.None ? Ok(r.Value) : Error(r);
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<SharedHousingDetails>> Create(SharedHousingRequest request, CancellationToken ct)
        {
            if (CurrentUserId is not { } userId) return Unauthorized();
            var r = await service.CreateAsync(request, userId, ct);
            return r.Error == ErrorType.None
                ? CreatedAtAction(nameof(GetById), new { id = r.Value!.Summary.SharedHousingId }, r.Value)
                : Error(r);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<SharedHousingDetails>> Update(int id, SharedHousingRequest request, CancellationToken ct)
        {
            if (CurrentUserId is not { } userId) return Unauthorized();
            var r = await service.UpdateAsync(id, request, userId, ct);
            return r.Error == ErrorType.None ? Ok(r.Value) : Error(r);
        }

        [HttpGet("draft")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<SharedHousingDetails>> GetDraft(CancellationToken ct)
        {
            if (CurrentUserId is not { } userId) return Unauthorized();
            var r = await service.GetDraftAsync(userId, ct);
            return r.Error == ErrorType.None ? Ok(r.Value) : Error(r);
        }

        [HttpPut("draft")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<SharedHousingDetails>> SaveDraft(SharedHousingDraftRequest request, CancellationToken ct)
        {
            if (CurrentUserId is not { } userId) return Unauthorized();
            var r = await service.SaveDraftAsync(request, userId, ct);
            return r.Error == ErrorType.None ? Ok(r.Value) : Error(r);
        }

        [HttpPost("draft/publish")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<SharedHousingDetails>> PublishDraft(CancellationToken ct)
        {
            if (CurrentUserId is not { } userId) return Unauthorized();
            var r = await service.PublishDraftAsync(userId, ct);
            return r.Error == ErrorType.None ? Ok(r.Value) : Error(r);
        }

        //// value = true إخفاء، false إظهار
        //[HttpPatch("{id:int}/hidden")]
        //[Authorize(Roles = "Student")]
        //public async Task<ActionResult> SetHidden(int id, ToggleRequest request, CancellationToken ct)
        //{
        //    if (CurrentUserId is not { } userId) return Unauthorized();
        //    return Empty(await service.SetOwnerHiddenAsync(id, request.Value!.Value, userId, ct));
        //}
    }

    
}
