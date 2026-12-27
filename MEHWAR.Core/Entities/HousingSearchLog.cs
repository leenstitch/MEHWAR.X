using MEHWAR.Core.Enums;

namespace MEHWAR.Core.Entities;

public class HousingSearchLog
{
    public int Id { get; set; }
    public Guid ConversationId { get; set; }
    public DateTime CreatedAt { get; set; }

    public int UniversityId { get; set; }
    public GenderType Gender { get; set; }
    public decimal MaxPrice { get; set; }
    public bool WholeRoom { get; set; }
    public int PlacesCount { get; set; }
    public int? RoomsCount { get; set; }
    public int? MaxWalkingMinutes { get; set; }
    public bool? Furnished { get; set; }
    public bool? Internet { get; set; }
    public bool? Water { get; set; }
    public bool? Heating { get; set; }
    public bool? Bills { get; set; }
    public string? AmenityIds { get; set; }   // مثل "1,3,5"

    public List<HousingSearchLogResult> Results { get; set; } = new();
}

public class HousingSearchLogResult
{
    public int Id { get; set; }
    public int LogId { get; set; }
    public int HousingId { get; set; }
    public int Rank { get; set; }
    public int MatchPercent { get; set; }
    public decimal PricePerPerson { get; set; }

    public HousingListing Housing { get; set; } = null!;
}