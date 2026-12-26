using MEHWAR.Application.Validation;
using System.ComponentModel.DataAnnotations;
using MEHWAR.Core.Enums;

namespace MEHWAR.Application.DTOs.Home;

// ---------- المرحلة 1: الأساسيات ----------
public class SaveBasicsRequest
{
    [Required, StringLength(150)]
    [NoHtml]
    public string Title { get; set; } = null!;

    [Range(1, int.MaxValue)] public int CityId { get; set; }
    [Range(1, int.MaxValue)] public int UniversityId { get; set; }
    [Range(1, int.MaxValue)] public int HousingTypeId { get; set; }

    [Required, StringLength(200)]
    [NoHtml]
    public string GeneralAddress { get; set; } = null!;

    [Range(1, 120)]
    public int? WalkingMinutesToUniversity { get; set; }

    [EnumDataType(typeof(GenderType))]
    public GenderType GenderType { get; set; }

    public bool IsFurnished { get; set; }

    [Range(1, 100000)]
    public decimal MonthlyPrice { get; set; }

    public DateTime? AvailableFrom { get; set; }

    public bool IncludesBills { get; set; }
    public bool IncludesInternet { get; set; }
    public bool IncludesWater { get; set; }
    public bool IncludesHeating { get; set; }
}

// ---------- المرحلة 2: العمارة ----------
public class SaveBuildingRequest
{
    [Range(1900, 2100)] public int? YearBuilt { get; set; }
    [Range(1, 10000)] public decimal AreaSqm { get; set; }
    [Range(0, 100)] public int ?UnitFloorNumber { get; set; }
    [Range(1, 100)] public int ?BuildingFloorsCount { get; set; }
    [Range(1, 1000)] public int ?BuildingApartmentsCount { get; set; }
    [Range(0, 20)] public int? BathroomsCount { get; set; }
    [Range(0, 10)] public int? LivingRoomsCount { get; set; }

    public bool HasElevator { get; set; }
    public bool HasParking { get; set; }
    public bool HasSecurity { get; set; }
}

// ---------- المرحلة 3: الغرف ----------
public class RoomInput
{
    [NoHtml]
    [StringLength(50)] public string? RoomName { get; set; }
    [Required, Range(1, 20)] public int? Capacity { get; set; }
    [Range(0, 20)] public int? AvailableSpots { get; set; }
    public bool IsReservedAsWhole { get; set; }

    [Range(0, 20)] public int? BedsCount { get; set; }
    [Range(0, 20)] public int? WardrobesCount { get; set; }
    [Range(0, 20)] public int? DesksCount { get; set; }
    [Range(0, 20)] public int? DeskChairsCount { get; set; }
    [Range(0, 20)] public int? ClothesRacksCount { get; set; }
    [Range(0, 20)]
    public int? NightstandsCount { get; set; }
    public bool HasPrivateBathroom { get; set; }
    public bool HasWindow { get; set; }
    public bool HasBalcony { get; set; }
    public bool HasAC { get; set; }
    public bool HasHeating { get; set; }
    [Range(1, 100000, ErrorMessage = "سعر الغرفة مطلوب")]
    public decimal MonthlyPrice { get; set; }   // حصة الطالب الواحد
}
public class UpdateRoomAvailabilityRequest
{
    [Range(0, 20)] public int AvailableSpots { get; set; }
    public bool IsReservedAsWhole { get; set; }
}
public class SaveRoomsRequest
{
    [MaxLength(20)]
    public List<RoomInput> Rooms { get; set; } = new();
}

public class RoomDto : RoomInput
{
    public int RoomId { get; set; }
}

// ---------- المرحلة 4: التجهيزات والشروط ----------
public class SaveAmenitiesRequest
{
    [MaxLength(100)]
    public List<int> AmenityIds { get; set; } = new();

    [StringLength(500)]
    [NoHtml]
    public string? Notes { get; set; }
}

// ---------- المرحلة 5: الصور والتواصل ----------
public class SaveContactRequest
{
    // يقبل 599123456 أو 0599123456
    [Required, RegularExpression(@"^0?5[69]\d{7}$")]
    public string Phone { get; set; } = null!;
}

public class ReorderImagesRequest
{
    [MaxLength(12)]
    [Required] public List<int> ImageIds { get; set; } = new();   // بالترتيب الجديد
    public int CoverImageId { get; set; }
}
public class SetVisibilityRequest
{
    public bool IsVisible { get; set; }
}

public class HousingVisibilityDto
{
    public int HousingId { get; set; }
    public ListingStatus Status { get; set; }       // 1 ظاهر | 2 مخفي من صاحب السكن
    public bool IsHiddenByAdmin { get; set; }
}
public class HousingImageDto
{
    public int ImageId { get; set; }
    public string ?ImageUrl { get; set; } = null!;
    public bool IsCover { get; set; }
    public int ?DisplayOrder { get; set; }
}

// ---------- الردود ----------
public class DraftStatusDto
{
    public int HousingId { get; set; }
    public string Status { get; set; } = null!;

    public bool BasicsDone { get; set; }
    public bool BuildingDone { get; set; }
    public bool RoomsDone { get; set; }
    public bool AmenitiesDone { get; set; }
    public bool ImagesDone { get; set; }
    public bool ContactDone { get; set; }

    public bool CanSubmit { get; set; }
}

public class HousingDraftDto
{
    public int HousingId { get; set; }
    public string Status { get; set; } = null!;

    public SaveBasicsRequest Basics { get; set; } = null!;
    public SaveBuildingRequest? Building { get; set; }
    public List<RoomDto> Rooms { get; set; } = new();
    public List<int> AmenityIds { get; set; } = new();
    public string? Notes { get; set; }
    public List<HousingImageDto> Images { get; set; } = new();
    public string? ContactPhone { get; set; }

    public DraftStatusDto Progress { get; set; } = null!;
}
public class AmenityDto
{
    public int AmenityId { get; set; }
    public string Name { get; set; } = null!;
}

public class HousingFullDto
{
    public int HousingId { get; set; }
    public string Title { get; set; } = null!;
    public string? Notes { get; set; }

    public decimal MonthlyPrice { get; set; }
    public decimal MaxMonthlyPrice { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public GenderType GenderType { get; set; }
    public bool IsFurnished { get; set; }
    public int? WalkingMinutesToUniversity { get; set; }

    public int CityId { get; set; }
    public string CityName { get; set; } = null!;
    public int UniversityId { get; set; }
    public string UniversityName { get; set; } = null!;
    public string GeneralAddress { get; set; } = null!;

    public int HousingTypeId { get; set; }
    public string HousingTypeName { get; set; } = null!;

    public bool IncludesBills { get; set; }
    public bool IncludesWater { get; set; }
    public bool IncludesInternet { get; set; }
    public bool IncludesHeating { get; set; }

    public string ContactPhone { get; set; } = null!;
    public bool IsVerified { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; }

    public SaveBuildingRequest? Building { get; set; }
    public List<RoomDto> Rooms { get; set; } = new();
    public int TotalAvailableSpots { get; set; }
    public List<AmenityDto> Amenities { get; set; } = new();
    public List<HousingImageDto> Images { get; set; } = new();

    // ---- للمالك ----
    public bool IsOwner { get; set; }
    public bool CanEdit { get; set; }                 // مالك + مش موثق
    public ListingStatus Status { get; set; }
    public bool IsHiddenByAdmin { get; set; }
}