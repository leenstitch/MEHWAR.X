using MEHWAR.Core.Entities.Identity;
using MEHWAR.Core.Enums;


namespace MEHWAR.Core.Entities;

public class HousingListing
{
    public int HousingId { get; set; }

    public int OwnerId { get; set; }

    public string ? Title { get; set; } = null!;

    public string? Description { get; set; } = null!;

    public string? Notes { get; set; }

    public int CityId { get; set; }

    public int UniversityId { get; set; }

    public int HousingTypeId { get; set; }

    public string ? GeneralAddress { get; set; } = null!;

    public string ? DetailedAddress { get; set; } = null!;

    public decimal MonthlyPrice { get; set; }
    public decimal MaxMonthlyPrice { get; set; }
    public GenderType GenderType { get; set; }

    public bool IsFurnished { get; set; }

    public string ? ContactPhone { get; set; } 
    public DateTime? AvailableFrom { get; set; }
    public bool IncludesBills { get; set; }
    public bool IncludesInternet { get; set; }
    public bool IncludesWater { get; set; }
    public bool IncludesHeating { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.Active;

    public bool IsHiddenByAdmin { get; set; } = false;

    public bool IsFeatured { get; set; } = false;
    public int? WalkingMinutesToUniversity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
    public bool IsVerified { get; set; } = false;

    public DateTime? VerifiedAt { get; set; }

    // Navigation Properties

    public ApplicationUser Owner { get; set; } = null!;

    public City City { get; set; } = null!;

    public University University { get; set; } = null!;

    public HousingType HousingType { get; set; } = null!;

    public HousingDetails? Details { get; set; }

    public ICollection<HousingRoom> Rooms { get; set; }
        = new List<HousingRoom>();

    public ICollection<HousingAmenity> HousingAmenities { get; set; }
        = new List<HousingAmenity>();

    public ICollection<HousingImage> Images { get; set; }
        = new List<HousingImage>();
}