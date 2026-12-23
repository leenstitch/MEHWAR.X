namespace MEHWAR.Application.DTOs.Home;

public record HousingMatchDto(
    int HousingId,
    int RoomId,
    string? Title,
    decimal Price,
    decimal FullRoomPrice,
    int Capacity,
    int AvailableSpots,
    int MatchPercent,
    int? WalkingMinutes,
    string? City,
    string? University,
    string? HousingType,
    bool IsFurnished,
    bool IncludesInternet,
    bool IncludesWater,
    bool IncludesHeating,
    bool IncludesBills,
    bool IsVerified,
    string? CoverImage,
    List<string> Amenities,
    List<string> Pros,
    List<string> Cons
);