using MEHWAR.Application.Validation;
using MEHWAR.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MEHWAR.Application.DTOs.SharedHousing
{
    // يستخدم للإنشاء والتعديل
    public class SharedHousingRequest
    {
        [Required, StringLength(150, MinimumLength = 5)]
        [NoHtml]
        public string Title { get; set; } = null!;

        [Required, Range(1, int.MaxValue)]
        public int? CityId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int? UniversityId { get; set; }

        [Required, StringLength(200)]
        [NoHtml]
        public string GeneralAddress { get; set; } = null!;

        [Required, StringLength(500)]
        [NoHtml]
        public string DetailedAddress { get; set; } = null!;

        [Required, Range(1d, 10000d)]
        public decimal? MonthlyPrice { get; set; }

        [Required, EnumDataType(typeof(GenderType))]
        public GenderType? GenderType { get; set; }

        [Required, StringLength(1000, MinimumLength = 10)]
        [NoHtml]
        public string RoommateDescription { get; set; } = null!;

        [Required] public bool? SleepsEarly { get; set; }
        [Required] public bool? IsSmoker { get; set; }

        [StringLength(500)]
        [NoHtml]
        public string? OtherHabits { get; set; }

        [Required, StringLength(100)]
        [NoHtml]
        public string Major { get; set; } = null!;

        [Required, Range(1, 7)]
        public int? StudyYear { get; set; }

        [Required, Range(1, 10)]
        public int? RoommatesNeeded { get; set; }

        [Required, RegularExpression(@"^\+?[0-9]{9,15}$", ErrorMessage = "رقم الهاتف غير صالح")]
        public string ContactPhone { get; set; } = null!;
    }

    public class SharedHousingQuery : IValidatableObject
    {
        public int? CityId { get; set; }
        public int? UniversityId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public GenderType? GenderType { get; set; }
        public bool? IsSmoker { get; set; }
        public bool? SleepsEarly { get; set; }
        public int? StudyYear { get; set; }
        [StringLength(100)] public string? Major { get; set; }
        [StringLength(100)] public string? Search { get; set; }
        public SharedHousingSort Sort { get; set; } = SharedHousingSort.Newest;
        [Range(1, 100000)] public int Page { get; set; } = 1;
        [Range(1, 50)] public int PageSize { get; set; } = 12;

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (MinPrice > MaxPrice)
                yield return new ValidationResult("أقل سعر أكبر من أعلى سعر", [nameof(MinPrice)]);
        }
    }

    public enum SharedHousingSort { Newest, PriceAsc, PriceDesc }

    // المسودة: كل الحقول اختيارية، والتحقق الكامل عند النشر
    public class SharedHousingDraftRequest
    {
        [NoHtml]
        [StringLength(150)] public string? Title { get; set; }
        public int? CityId { get; set; }
        public int? UniversityId { get; set; }
        [NoHtml]
        [StringLength(200)] public string? GeneralAddress { get; set; }
        [NoHtml]
        [StringLength(500)] public string? DetailedAddress { get; set; }
        [Range(1d, 10000d)] public decimal? MonthlyPrice { get; set; }
        [EnumDataType(typeof(GenderType))] public GenderType? GenderType { get; set; }
        [NoHtml]
        [StringLength(1000)] public string? RoommateDescription { get; set; }
        public bool? SleepsEarly { get; set; }
        public bool? IsSmoker { get; set; }
        [NoHtml]
        [StringLength(500)] public string? OtherHabits { get; set; }
        [NoHtml]
        [StringLength(100)] public string? Major { get; set; }
        [Range(1, 7)] public int? StudyYear { get; set; }
        [Range(1, 10)] public int? RoommatesNeeded { get; set; }
        [StringLength(16)] public string? ContactPhone { get; set; }
    }

    public class ToggleRequest
    {
        [Required] public bool? Value { get; set; }
    }

    public record SharedHousingSummary(
        int SharedHousingId, string? Title, int? CityId, int? UniversityId, string? GeneralAddress,
        decimal? MonthlyPrice, GenderType? GenderType, string? Major, int? StudyYear, int? RoommatesNeeded,
        bool? SleepsEarly, bool? IsSmoker, ListingStatus Status, bool IsFeatured,
       bool IsHiddenByAdmin, bool IsMine, DateTime CreatedAt);

    // DetailedAddress و ContactPhone يرجعوا null للزائر غير المسجل
    public record SharedHousingDetails(
        SharedHousingSummary Summary, string? DetailedAddress, string? RoommateDescription,
        string? OtherHabits, string? ContactPhone, DateTime? UpdatedAt);

    public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
}