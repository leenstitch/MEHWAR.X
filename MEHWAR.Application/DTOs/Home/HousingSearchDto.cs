using MEHWAR.Core.Enums;

namespace MEHWAR.Application.DTOs.Home;

public record HousingSearchDto(
    int UniversityId,
    GenderType Gender,
    decimal MaxPrice,
    bool WholeRoom,
    int? MaxWalkingMinutes,
    bool? Furnished,
    bool? Internet,
    bool? Water,
    bool? Heating,
    bool? Bills,
    int PlacesCount = 1,
    int? RoomsCount = null,
    List<int>? AmenityIds = null
    );