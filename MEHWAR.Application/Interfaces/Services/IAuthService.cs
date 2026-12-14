using MEHWAR.Application.DTOs.Auth;

namespace MEHWAR.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterStudentAsync(RegisterStudentRequest request);

    Task<AuthResult> RegisterOwnerAsync(RegisterOwnerRequest request);

    Task<AuthResult> RegisterProviderAsync(RegisterProviderRequest request);

    Task<AuthResult> LoginAsync(LoginRequest request);

    Task<AuthResult> RefreshAsync(string refreshToken);

    // Logs out the current device only (revokes the given refresh token)
    Task LogoutCurrentAsync(string refreshToken);

    // Logs out every device (revokes all refresh tokens + bumps TokenVersion)
    Task LogoutAsync(int userId);
}