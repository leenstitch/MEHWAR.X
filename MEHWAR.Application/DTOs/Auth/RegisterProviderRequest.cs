using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.Auth;

public class RegisterProviderRequest
{
    [Required]
    [MaxLength(150)]
    public string BusinessName { get; set; } = null!;

    [Required]
    public int CityId { get; set; }

    [Required]
    public int ServiceCategoryId { get; set; }

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = null!;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;
}