namespace MEHWAR.Application.DTOs.Assistant;

public record HousingComparisonItemDto(
    int HousingId,
    int RoomId,
    bool WholeRoom,
    string? Title,
    string? City,
    string? University,
    string? HousingType,
    decimal RoomPrice,
    decimal PricePerStudent,
    int Capacity,
    int AvailableSpots,
    int? WalkingMinutes,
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

public record HousingComparisonDto(
    string Summary,
    int? RecommendedHousingId,
    int? RecommendedRoomId,
    string? RecommendationReason,
    List<ComparisonCriterionDto> Comparisons,
    List<HousingComparisonItemDto> Items
);

public record ComparisonCriterionDto(
    string Key,
    string Label,
    string Status,
    int? WinnerHousingId,
    int? WinnerRoomId,
    string Description
);