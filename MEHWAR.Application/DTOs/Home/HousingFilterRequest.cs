using System.ComponentModel.DataAnnotations;
using MEHWAR.Core.Enums;

namespace MEHWAR.Application.DTOs.Home;

public class HousingFilterRequest : IValidatableObject
{
    public int? UniversityId { get; set; }

    // الميزانية (الفرونت بيحدد 300 - 3000)
    [Range(0, 1000000)] public decimal? MinPrice { get; set; }
    [Range(0, 1000000)] public decimal? MaxPrice { get; set; }

    // وقت المشي بالدقائق (الفرونت بيحدد 2 - 20)
    [Range(0, 240)] public int? MinWalkingMinutes { get; set; }
    [Range(0, 240)] public int? MaxWalkingMinutes { get; set; }

    public int? HousingTypeId { get; set; }
    public GenderType? GenderType { get; set; }

    // الأسعار تشمل: true = بس اللي بيشمل. (false أو فاضي = بدون فلترة)
    public bool? IncludesBills { get; set; }
    public bool? IncludesWater { get; set; }
    public bool? IncludesInternet { get; set; }
    public bool? IncludesHeating { get; set; }

    // true = موثق بس، false = غير موثق بس، فاضي = الكل
    public bool? IsVerified { get; set; }

    [Range(1, 100000)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 12;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPrice > MaxPrice)
            yield return new ValidationResult("الحد الأدنى للسعر أكبر من الحد الأعلى", new[] { nameof(MinPrice) });

        if (MinWalkingMinutes > MaxWalkingMinutes)
            yield return new ValidationResult("الحد الأدنى لوقت المشي أكبر من الحد الأعلى", new[] { nameof(MinWalkingMinutes) });
    }
}

public class HousingListItemDto
{
    public int HousingId { get; set; }
    public string Title { get; set; } = null!;
    public decimal MonthlyPrice { get; set; }
    public decimal MaxMonthlyPrice { get; set; }
    public string GeneralAddress { get; set; } = null!;
    public string CityName { get; set; } = null!;
    public string UniversityName { get; set; } = null!;

    public int HousingTypeId { get; set; }
    public string HousingTypeName { get; set; } = null!;
    public GenderType GenderType { get; set; }
    public bool IsFurnished { get; set; }

    public bool IsVerified { get; set; }
    public bool IsFeatured { get; set; }

    public string? CoverImageUrl { get; set; }
    public int AvailableSpots { get; set; }
    public int? WalkingMinutesToUniversity { get; set; }
    public string ContactPhone { get; set; } = null!;

    public bool IncludesBills { get; set; }
    public bool IncludesWater { get; set; }
    public bool IncludesInternet { get; set; }
    public bool IncludesHeating { get; set; }
    public int ImagesCount { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public decimal? AreaSqm { get; set; }
    public int TotalCapacity { get; set; }

    // ---- للمالك ----
    public bool IsOwner { get; set; }                 // السكن للمستخدم الحالي (للعلامة "هاد سكنك")
    public bool CanEdit { get; set; }                 // مالك + مش موثق
    public ListingStatus Status { get; set; }         // 1 ظاهر | 2 مخفي من صاحب السكن
    public bool IsHiddenByAdmin { get; set; }         // مخفي من الأدمن
}