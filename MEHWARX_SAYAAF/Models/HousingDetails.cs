using MEHWARX_SAYAAF.Models.Enums;

namespace MEHWARX_SAYAAF.Models;

public class HousingDetails
{
    public int HousingId { get; set; }

    public int? BuildingFloorsCount { get; set; }

    public int? UnitFloorNumber { get; set; }

    public int? BuildingApartmentsCount { get; set; }

    public bool HasSecurity { get; set; }

    public bool HasElevator { get; set; }

    public bool HasParking { get; set; }

    public int? YearBuilt { get; set; }

    public decimal? AreaSqm { get; set; }

    public int? BathroomsCount { get; set; }

    public int? LivingRoomsCount { get; set; }

    // Navigation Property

    public HousingListing HousingListing { get; set; } = null!;
}