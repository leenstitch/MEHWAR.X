namespace MEHWAR.Application.DTOs.Assistant;

public class HousingCriteriaDto
{
    public int? UniversityId { get; set; }
    public string? Gender { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? WholeRoom { get; set; }

    public int? MaxWalkingMinutes { get; set; }

    public bool? Furnished { get; set; }
    public bool? Internet { get; set; }
    public bool? Water { get; set; }
    public bool? Heating { get; set; }
    public bool? Bills { get; set; }
}