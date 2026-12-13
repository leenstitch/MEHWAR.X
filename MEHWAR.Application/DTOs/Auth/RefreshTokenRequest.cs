using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.Auth;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}