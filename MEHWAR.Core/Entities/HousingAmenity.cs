namespace MEHWAR.Core.Entities;

public class HousingAmenity
{
    public int HousingId { get; set; }

    public int AmenityId { get; set; }

    // Navigation Properties

    public HousingListing HousingListing { get; set; } = null!;

    public Amenity Amenity { get; set; } = null!;
}