using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Core.Entities;

public class HousingRoom
{
    public int RoomId { get; set; }

    public int HousingId { get; set; }

    public string? RoomName { get; set; }

    public int ?Capacity { get; set; }

    public int? OccupiedCount { get; set; } = 0;

    public bool IsReservedAsWhole { get; set; } = false;

    public int ?BedsCount { get; set; }

    public int? WardrobesCount { get; set; }

    public int ?DesksCount { get; set; }

    public int? DeskChairsCount { get; set; }

    public int ?ClothesRacksCount { get; set; }
    public int? NightstandsCount { get; set; }
    public bool HasPrivateBathroom { get; set; }

    public bool HasWindow { get; set; }

    public bool HasBalcony { get; set; }

    public bool HasAC { get; set; }

    public bool HasHeating { get; set; }

    // Navigation Property

    public HousingListing HousingListing { get; set; } = null!;

    // Calculated Property - Not Stored in Database

    public int AvailableSpots =>
     IsReservedAsWhole ? 0 : (Capacity ?? 0) - (OccupiedCount ?? 0);
    [Range(1, 100000, ErrorMessage = "سعر الغرفة مطلوب")]
    public decimal MonthlyPrice { get; set; }
   

}