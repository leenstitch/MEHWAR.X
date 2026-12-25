using Azure;
using Azure.Core;
using MEHWARX_SAYAAF.DTOs.Auth;
using MEHWARX_SAYAAF.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
//*********************
namespace MEHWARX_SAYAAF.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [EnableRateLimiting("auth")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private const string RefreshCookieName = "refreshToken";

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register/student")]
        public async Task<IActionResult> RegisterStudent(
            RegisterStudentRequest request)
        {
            var result = await _auth.RegisterStudentAsync(request);

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

            return Ok(result.Response);
        }

        [HttpPost("register/owner")]
        public async Task<IActionResult> RegisterOwner(
            RegisterOwnerRequest request)
        {
            var result = await _auth.RegisterOwnerAsync(request);

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

            return Ok(result.Response);
        }

        [HttpPost("register/provider")]
        public async Task<IActionResult> RegisterProvider(
            RegisterProviderRequest request)
        {
            var result = await _auth.RegisterProviderAsync(request);

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

            return Ok(result.Response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _auth.LoginAsync(request);

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

            return Ok(result.Response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            if (!Request.Cookies.TryGetValue(
                RefreshCookieName,
                out var refreshToken) ||
                string.IsNullOrWhiteSpace(refreshToken))
            {
                return Unauthorized(new
                {
                    message = "انتهت الجلسة، سجّل الدخول من جديد"
                });
            }

            var result = await _auth.RefreshAsync(refreshToken);

            SetRefreshCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

            return Ok(result.Response);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = int.Parse(
                User.FindFirst("sub")!.Value);

            await _auth.LogoutAsync(userId);

            DeleteRefreshCookie();

            return NoContent();
        }

        // ---------------- Cookie Helpers ----------------

        // One place for the cookie settings: delete must use the same
        // attributes (Path/Secure/SameSite) or the browser may keep the cookie.
        private static CookieOptions BuildCookieOptions(DateTime? expiresAt = null)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth"
            };

            if (expiresAt is not null)
            {
                options.Expires = new DateTimeOffset(
                    DateTime.SpecifyKind(expiresAt.Value, DateTimeKind.Utc));
            }

            return options;
        }

        private void SetRefreshCookie(string refreshToken, DateTime expiresAt)
        {
            Response.Cookies.Append(
                RefreshCookieName,
                refreshToken,
                BuildCookieOptions(expiresAt));
        }

        private void DeleteRefreshCookie()
        {
            Response.Cookies.Delete(
                RefreshCookieName,
                BuildCookieOptions());
        }
    }
}