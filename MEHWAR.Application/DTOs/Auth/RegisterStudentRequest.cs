using MEHWAR.Application.Validation;
using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.Auth;

public class RegisterStudentRequest
{
    [Required]
    [MaxLength(150)]
    [MinLength(2)]
    [NoHtml]
    public string FullName { get; set; } = null!;

    [MaxLength(256)]
    public string? UniversityEmail { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [Required]
    public int UniversityId { get; set; }

    [Required]
    [MinLength(10)]
    [MaxLength(128)]
    public string Password { get; set; } = null!;

    [Required]
    [Compare(nameof(Password))]
    [MaxLength(128)]
    public string ConfirmPassword { get; set; } = null!;
}