namespace MEHWAR.Application.DTOs.Assistant;

public class HousingCriteriaDto
{
    public int? UniversityId { get; set; }
    public string? Gender { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MaxTotalPrice { get; set; }
    public bool? WholeRoom { get; set; }
    public int? PlacesCount { get; set; }
    public int? RoomsCount { get; set; }   // 0 = مش فارقة
    public int? MaxWalkingMinutes { get; set; }
    public bool? Furnished { get; set; }
    public bool? Internet { get; set; }
    public bool? Water { get; set; }
    public bool? Heating { get; set; }
    public bool? Bills { get; set; }
    public List<int>? AmenityIds { get; set; }
}