namespace MEHWARX_SAYAAF.Models;

public class City
{
    public int CityId { get; set; }

    public string Name { get; set; } = null!;

    // Navigation Properties

    public ICollection<University> Universities { get; set; }
        = new List<University>();

    public ICollection<HousingListing> HousingListings { get; set; }
        = new List<HousingListing>();

    public ICollection<SharedHousingListing> SharedHousingListings { get; set; }
        = new List<SharedHousingListing>();

    public ICollection<Service> Services { get; set; }
        = new List<Service>();
}