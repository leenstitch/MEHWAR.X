namespace MEHWAR.Application.DTOs.Demand;

public record DemandItemDto(string Name, int Percent);

public record OwnerCityDto(int CityId, string Name);

public record CityDemandDto(
    int CityId,
    string CityName,
    int Days,
    bool EnoughData,
    List<DemandItemDto> Top,
    string? Summary,
    bool SummaryFromAi);