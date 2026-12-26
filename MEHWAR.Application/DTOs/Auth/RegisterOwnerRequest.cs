using MEHWAR.Application.Validation;
using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.Auth;

public class RegisterOwnerRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(150)]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "الاسم يحتوي على رموز غير مسموحة")]
    [NoHtml]
    public string FullName { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }

    [Required]
    [Phone]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    [MinLength(10)]
    [MaxLength(128)]
    public string Password { get; set; } = null!;

    [Required]
    [MaxLength(128)]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;
}