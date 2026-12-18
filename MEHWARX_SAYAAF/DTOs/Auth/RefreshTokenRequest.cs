using System.ComponentModel.DataAnnotations;

namespace MEHWARX_SAYAAF.DTOs.Auth;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}