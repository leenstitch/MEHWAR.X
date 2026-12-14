using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.Auth;

public class RegisterStudentRequest
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = null!;

    public string? UniversityEmail { get; set; }

    public string? PhoneNumber { get; set; }

    [Required]
    public int UniversityId { get; set; }

    [Required]
    [MinLength(10)]
    public string Password { get; set; } = null!;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;
}