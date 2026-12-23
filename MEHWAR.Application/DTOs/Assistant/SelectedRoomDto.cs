
namespace MEHWAR.Application.DTOs.Assistant;

public record SelectedRoomDto(
    int HousingId,
    int RoomId,
    bool WholeRoom
);
