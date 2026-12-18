namespace MEHWARX_SAYAAF.Models;

    public class University
    {
        public int UniversityId { get; set; }

        public string Name { get; set; } = null!;

        public int CityId { get; set; }

        // Navigation Properties

        public City City { get; set; } = null!;

        public ICollection<StudentProfile> StudentProfiles { get; set; }
            = new List<StudentProfile>();

        public ICollection<HousingListing> HousingListings { get; set; }
            = new List<HousingListing>();

        public ICollection<SharedHousingListing> SharedHousingListings { get; set; }
            = new List<SharedHousingListing>();
    }

