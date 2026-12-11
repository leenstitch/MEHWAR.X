
namespace MEHWAR.Application.DTOs.Auth;

public class AuthResult
{
    public AuthResponse Response { get; set; } = null!;

    public string RefreshToken { get; set; } = null!;

    public DateTime RefreshTokenExpiresAt { get; set; }
}
