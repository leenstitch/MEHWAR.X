namespace MEHWARX_SAYAAF.Models;

public class HousingType
{
    public int HousingTypeId { get; set; }

    public string Name { get; set; } = null!;

    // Navigation Properties

    public ICollection<HousingListing> HousingListings { get; set; }
        = new List<HousingListing>();
}