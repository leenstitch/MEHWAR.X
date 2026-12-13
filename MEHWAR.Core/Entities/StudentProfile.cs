using MEHWAR.Core.Entities.Identity;

namespace MEHWAR.Core.Entities;

public class StudentProfile
{
    public int UserId { get; set; }

    public int UniversityId { get; set; }

    public string? UniversityEmail { get; set; }

    public string? StudentCardNumber { get; set; }

    public bool IsVerified { get; set; } = false;

    // Navigation Properties

    public ApplicationUser User { get; set; } = null!;

    public University University { get; set; } = null!;
}