using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.DTOs.Home
{
    public class FeaturedServiceDto
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = null!;
        public int ServiceCategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CityName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? WorkingHours { get; set; }
        public string? ImageUrl { get; set; }
        public string ContactPhone { get; set; } = null!;
        public bool IsVerified { get; set; }
        public List<string> Tags { get; set; } = new();
        public TimeOnly? OpenTime { get; set; }
        public TimeOnly? CloseTime { get; set; }
       
    }
}
