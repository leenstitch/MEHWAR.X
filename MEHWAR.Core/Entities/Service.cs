
using MEHWAR.Core.Entities.Identity;
using MEHWAR.Core.Enums;
using System.Diagnostics;

namespace MEHWAR.Core.Entities;

public class Service
{
    public int ServiceId { get; set; }

    public int ProviderId { get; set; }

    public int ServiceCategoryId { get; set; }

    public int CityId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ContactPhone { get; set; } = null!;

    public string? SocialMediaAccount { get; set; }

    public string? WorkingHours { get; set; }

    public string Address { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string? ImagePublicId { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.Active;

    public bool IsHiddenByAdmin { get; set; } = false;

    public bool IsFeatured { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties

    public ApplicationUser Provider { get; set; } = null!;

    public ServiceCategory ServiceCategory { get; set; } = null!;

    public City City { get; set; } = null!;
    //public int? WalkingMinutesToUniversity { get; set; }

    public bool IsVerified { get; set; } = false;

    public DateTime? VerifiedAt { get; set; }

    // تاغات مفصولة بفاصلة: "واي فاي,أجواء هادية,مقابس كهرباء"
    public string? Tags { get; set; }

    public TimeOnly? OpenTime { get; set; }

    public TimeOnly? CloseTime { get; set; }
   

    public int? UniversityId { get; set; }
    public University? University { get; set; }

    public int? WalkingMinutesToUniversity { get; set; }

    public PriceLevel? PriceLevel { get; set; }

    public bool IsHiddenByProvider { get; set; } = false;
}
