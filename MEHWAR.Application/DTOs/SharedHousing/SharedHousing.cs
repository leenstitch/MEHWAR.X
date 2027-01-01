using MEHWAR.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.DTOs.SharedHousing
{
    public class SharedHousingRequest
    {
        [Required, StringLength(150)]
        public string Title { get; set; } = "";

        [Required] public int? CityId { get; set; }
        [Required] public int? UniversityId { get; set; }

        [Required, StringLength(200)]
        public string GeneralAddress { get; set; } = "";

        [Required, StringLength(200)]
        public string DetailedAddress { get; set; } = "";

        [Required, Range(1, 10000)]
        public decimal? MonthlyPrice { get; set; }

        [Required, EnumDataType(typeof(GenderType))]
        public GenderType? GenderType { get; set; }

        [Required, StringLength(300, MinimumLength = 10)]
        public string RoommateDescription { get; set; } = "";

        [Required] public bool? SleepsEarly { get; set; }
        [Required] public bool? IsSmoker { get; set; }

        [StringLength(2000)]
        public string? OtherHabits { get; set; }

        [Required, StringLength(100)]
        public string Major { get; set; } = "";

        [Required, Range(1, 7)]
        public int? StudyYear { get; set; }

        [Required, Range(1, 10)]
        public int? RoommatesNeeded { get; set; }

        [Required, RegularExpression(@"^\+97[02]5\d{8}$", ErrorMessage = "رقم الواتساب غير صحيح")]
        public string ContactPhone { get; set; } = "";
    }

    // المسودة: كل الحقول اختيارية
    public class SharedHousingDraftRequest
    {
        [StringLength(150)] public string? Title { get; set; }
        public int? CityId { get; set; }
        public int? UniversityId { get; set; }
        [StringLength(200)] public string? GeneralAddress { get; set; }
        [StringLength(200)] public string? DetailedAddress { get; set; }
        [Range(0, 10000)] public decimal? MonthlyPrice { get; set; }
        [EnumDataType(typeof(GenderType))] public GenderType? GenderType { get; set; }
        [StringLength(300)] public string? RoommateDescription { get; set; }
        public bool? SleepsEarly { get; set; }
        public bool? IsSmoker { get; set; }
        [StringLength(2000)] public string? OtherHabits { get; set; }
        [StringLength(100)] public string? Major { get; set; }
        [Range(1, 7)] public int? StudyYear { get; set; }
        [Range(1, 10)] public int? RoommatesNeeded { get; set; }
        [StringLength(20)] public string? ContactPhone { get; set; }
    }

    public record SharedHousingSummary(
        int SharedHousingId, string? Title, int? CityId, int? UniversityId,
        string? GeneralAddress, decimal MonthlyPrice, int? GenderType, string? Major,
        int? StudyYear, int? RoommatesNeeded, bool? SleepsEarly, bool? IsSmoker,
        int Status, bool IsFeatured, bool IsHiddenByAdmin, bool IsMine, DateTime CreatedAt);

    public record SharedHousingDetails(
        SharedHousingSummary Summary, string? DetailedAddress, string? RoommateDescription,
        string? OtherHabits, string? ContactPhone, DateTime? UpdatedAt);

    public enum SharedHousingSort
    {
        Newest,
        PriceAsc,
        PriceDesc
    }

    public class SharedHousingQuery
    {
        [Range(1, 100000)]
        public int Page { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 12;

        public int? CityId { get; set; }
        public int? UniversityId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public GenderType? GenderType { get; set; }
        public bool? IsSmoker { get; set; }
        public bool? SleepsEarly { get; set; }
        public int? StudyYear { get; set; }
        public string? Major { get; set; }
        public string? Search { get; set; }
        public SharedHousingSort Sort { get; set; } = SharedHousingSort.Newest;
    }
}