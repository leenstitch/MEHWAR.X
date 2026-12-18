using MEHWARX_SAYAAF.DTOs.Users;
using MEHWARX_SAYAAF.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MEHWARX_SAYAAF.Controllers
{
    [ApiController]
    [Route("api/v1/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<ActionResult<CurrentUserDto>> GetMe()
        {
            // ASP.NET أحياناً بحوّل sub إلى NameIdentifier
            var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(sub, out var userId))
            {
                return Unauthorized();
            }

            var user = await _userService.GetCurrentUserAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }
    }
}