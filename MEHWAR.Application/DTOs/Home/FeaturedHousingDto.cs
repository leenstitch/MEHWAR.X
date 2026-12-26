using MEHWAR.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.DTOs.Home
{
    public class FeaturedHousingDto
    {
        public int HousingId { get; set; }
        public string Title { get; set; } = null!;
        public decimal MonthlyPrice { get; set; }
        public decimal? MaxMonthlyPrice { get; set; }
        public string GeneralAddress { get; set; } = null!;
        public string CityName { get; set; } = null!;
        public string UniversityName { get; set; } = null!;
       // public string HousingTypeName { get; set; } = null!;
        public GenderType GenderType { get; set; }
     //   public bool IsFurnished { get; set; }
        public bool IsVerified { get; set; }
        public string? CoverImageUrl { get; set; }
        public int AvailableSpots { get; set; }
        public string ContactPhone { get; set; } = null!;
        public List<string> Amenities { get; set; } = new();
        public int? WalkingMinutesToUniversity { get; set; }
    }
}
