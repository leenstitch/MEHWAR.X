
using MEHWAR.Application.DTOs.Auth;

namespace MEHWAR.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterStudentAsync(RegisterStudentRequest request);

    Task<AuthResult> RegisterOwnerAsync(RegisterOwnerRequest request);

    Task<AuthResult> RegisterProviderAsync(RegisterProviderRequest request);

    Task<AuthResult> LoginAsync(LoginRequest request);

    Task<AuthResult> RefreshAsync(string refreshToken);

    Task LogoutAsync(int userId);
}



//using MEHWAR.Application.DTOs.Auth;

//namespace MEHWAR.Application.Interfaces.Services;

//public interface IAuthService
//{
//    Task<AuthResponse> RegisterStudentAsync(RegisterStudentRequest request);
//    Task<AuthResponse> RegisterOwnerAsync(RegisterOwnerRequest request);
//    Task<AuthResponse> RegisterProviderAsync(RegisterProviderRequest request);
//    Task<AuthResponse> LoginAsync(LoginRequest request);
//    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request);
//    Task LogoutAsync(int userId);
//}