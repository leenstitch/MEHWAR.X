using MEHWARX_SAYAAF.Models.Enums;

namespace MEHWARX_SAYAAF.Models;

public class Amenity
{
    public int AmenityId { get; set; }

    public string Name { get; set; } = null!;

    public AmenityCategory Category { get; set; }

    // Navigation Property

    public ICollection<HousingAmenity> HousingAmenities { get; set; }
        = new List<HousingAmenity>();
}