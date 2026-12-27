namespace MEHWAR.Application.DTOs.Home;

public record RoomAllocationDto(
    int RoomId, string? RoomName, int Places, int Capacity,
    int AvailableSpots, decimal PricePerStudent, decimal Cost);

public record HousingMatchDto(
    int HousingId, string? Title, decimal PricePerPerson, decimal TotalPrice,
    List<RoomAllocationDto> Rooms, int MatchPercent, int? WalkingMinutes,
    string? City, string? University, string? HousingType,
    bool IsFurnished, bool IncludesInternet, bool IncludesWater,
    bool IncludesHeating, bool IncludesBills, bool IsVerified,
    string? CoverImage, List<string> Amenities,
    List<string> Pros, List<string> Cons);