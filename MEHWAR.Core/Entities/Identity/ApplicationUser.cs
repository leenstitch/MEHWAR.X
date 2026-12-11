using Microsoft.AspNetCore.Identity;

namespace MEHWAR.Core.Entities.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = null!;

    public int TokenVersion { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties

    public StudentProfile? StudentProfile { get; set; }

    public HousingOwnerProfile? HousingOwnerProfile { get; set; }

    public ProviderProfile? ProviderProfile { get; set; }
    public ICollection<HousingListing> HousingListings { get; set; }
        = new List<HousingListing>();

    public ICollection<SharedHousingListing> SharedHousingListings { get; set; }
        = new List<SharedHousingListing>();

    public ICollection<Service> Services { get; set; }
        = new List<Service>();

    public ICollection<RefreshToken> RefreshTokens { get; set; }
        = new List<RefreshToken>();
}