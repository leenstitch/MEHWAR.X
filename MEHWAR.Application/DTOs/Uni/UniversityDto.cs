using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.DTOs.Uni
{
    public class UniversityDto
    {
        public int UniversityId { get; set; }
        public string Name { get; set; } = null!;
        public int CityId { get; set; }
        public string CityName { get; set; } = null!;
    }
}
