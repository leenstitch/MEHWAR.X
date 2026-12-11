

namespace MEHWAR.Application.DTOs.Auth;

public class AuthResponse
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string AccessToken { get; set; } = null!;

    public DateTime AccessTokenExpiresAt { get; set; }
}

//namespace MEHWAR.Application.DTOs.Auth;

//public class AuthResponse
//{
//    public int UserId { get; set; }
//    public string FullName { get; set; } = null!;
//    public string Role { get; set; } = null!;
//    public string AccessToken { get; set; } = null!;
//    public DateTime AccessTokenExpiresAt { get; set; }
//    public string RefreshToken { get; set; } = null!;
//    public DateTime RefreshTokenExpiresAt { get; set; }
//}