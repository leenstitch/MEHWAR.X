using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.Auth;

public class LoginRequest
{
    // Email or phone number
    [Required]
    [MaxLength(256)]
    public string Identifier { get; set; } = null!;

    // No MinLength here on purpose: login must accept any existing password
    [Required]
    [MaxLength(128)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
}