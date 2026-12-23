
namespace MEHWAR.Application.DTOs.Assistant;

public record HousingComparisonRequest(
    List<SelectedRoomDto> Rooms,
    HousingComparisonPreferencesDto? Preferences = null
);

public record HousingComparisonPreferencesDto(
    decimal? MaxPrice,
    int? MaxWalkingMinutes,
    bool? Furnished,
    bool? Internet,
    bool? Water,
    bool? Heating,
    bool? Bills
);
