using MEHWAR.Core.Entities.Identity;
using MEHWAR.Core.Enums;

namespace MEHWAR.Core.Entities;

public class SharedHousingListing
{
    public int SharedHousingId { get; set; }
    public int StudentId { get; set; }
    public string? Title { get; set; }
    public int? CityId { get; set; }
    public int? UniversityId { get; set; }
    public string? GeneralAddress { get; set; }
    public string? DetailedAddress { get; set; }
    public decimal MonthlyPrice { get; set; }
    public GenderType? GenderType { get; set; }
    public string? RoommateDescription { get; set; }
    public bool? SleepsEarly { get; set; }
    public bool? IsSmoker { get; set; }
    public string? OtherHabits { get; set; }
    public string? Major { get; set; }
    public int? StudyYear { get; set; }
    public int? RoommatesNeeded { get; set; }
    public string? ContactPhone { get; set; }
    public ListingStatus Status { get; set; } = ListingStatus.Active;
    public bool IsHiddenByAdmin { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser Student { get; set; } = null!;
    public City? City { get; set; }
    public University? University { get; set; }
}