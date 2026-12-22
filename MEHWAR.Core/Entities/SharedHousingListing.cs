using MEHWAR.Core.Entities.Identity;
using MEHWAR.Core.Enums;

namespace MEHWAR.Core.Entities;

public class SharedHousingListing
{
    public int SharedHousingId { get; set; }

    public int StudentId { get; set; }

    public string ?Title { get; set; } = null!;

    public int? CityId { get; set; }

    public int ?UniversityId { get; set; }

    public string? GeneralAddress { get; set; } = null!;

    public string? DetailedAddress { get; set; } = null!;

    public decimal MonthlyPrice { get; set; }

    public GenderType ? GenderType { get; set; }

    public string ?RoommateDescription { get; set; } = null!;

    public bool? SleepsEarly { get; set; }

    public bool ? IsSmoker { get; set; }

    public string? OtherHabits { get; set; }

    public string ?Major { get; set; } = null!;

    public int ?StudyYear { get; set; }

    public int? RoommatesNeeded { get; set; }

    public string ContactPhone { get; set; } = null!;

    public ListingStatus Status { get; set; } = ListingStatus.Active;

    public bool IsHiddenByAdmin { get; set; } = false;

    public bool IsFeatured { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties

    public ApplicationUser Student { get; set; } = null!;

    public City? City { get; set; } = null!;

    public University ? University { get; set; } = null!;
}