
using MEHWAR.Application.DTOs.Auth;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MEHWARX.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IWebHostEnvironment _environment;
    private const string RefreshCookieName = "refreshToken";

    public AuthController(IAuthService auth, IWebHostEnvironment environment)
    {
        _auth = auth;
        _environment = environment;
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

    private void SetRefreshCookie(string refreshToken, DateTime expiresAt)
    {
        Response.Cookies.Append(
            RefreshCookieName,
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = new DateTimeOffset(
                    DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc)),
                Path = "/api/auth"
            });
    }

    private void DeleteRefreshCookie()
    {
        Response.Cookies.Delete(
            RefreshCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/api/auth"
            });
    }
}
//using MEHWAR.Application.DTOs.Auth;
//using MEHWAR.Application.Interfaces.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace MEHWARX.Controllers;

//[ApiController]
//[Route("api/auth")]
//public class AuthController : ControllerBase
//{
//    private readonly IAuthService _auth;

//    public AuthController(IAuthService auth) => _auth = auth;

//    [HttpPost("register/student")]
//    public async Task<IActionResult> RegisterStudent(RegisterStudentRequest request)
//        => Ok(await _auth.RegisterStudentAsync(request));

//    [HttpPost("register/owner")]
//    public async Task<IActionResult> RegisterOwner(RegisterOwnerRequest request)
//        => Ok(await _auth.RegisterOwnerAsync(request));

//    [HttpPost("register/provider")]
//    public async Task<IActionResult> RegisterProvider(RegisterProviderRequest request)
//        => Ok(await _auth.RegisterProviderAsync(request));

//    [HttpPost("login")]
//    public async Task<IActionResult> Login(LoginRequest request)
//        => Ok(await _auth.LoginAsync(request));

//    [HttpPost("refresh")]
//    public async Task<IActionResult> Refresh(RefreshTokenRequest request)
//        => Ok(await _auth.RefreshAsync(request));

//    [Authorize]
//    [HttpPost("logout")]
//    public async Task<IActionResult> Logout()
//    {
//        await _auth.LogoutAsync(int.Parse(User.FindFirst("sub")!.Value));
//        return NoContent();
//    }
//}