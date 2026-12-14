using MEHWAR.Application.DTOs.Home;

namespace MEHWAR.Application.Interfaces.Services;

public interface IHousingDraftService
{
    Task<DraftStatusDto> CreateAsync(int ownerId, SaveBasicsRequest req, CancellationToken ct);
    Task<DraftStatusDto> UpdateBasicsAsync(int ownerId, int id, SaveBasicsRequest req, CancellationToken ct);
    Task<DraftStatusDto> SaveBuildingAsync(int ownerId, int id, SaveBuildingRequest req, CancellationToken ct);
    Task<DraftStatusDto> SaveRoomsAsync(int ownerId, int id, SaveRoomsRequest req, CancellationToken ct);
    Task<DraftStatusDto> SaveAmenitiesAsync(int ownerId, int id, SaveAmenitiesRequest req, CancellationToken ct);
    Task<DraftStatusDto> SaveContactAsync(int ownerId, int id, SaveContactRequest req, CancellationToken ct);

    Task<List<HousingImageDto>> UploadImagesAsync(int ownerId, int id,
     IReadOnlyList<ImageUploadInput> files, CancellationToken ct);
    Task<DraftStatusDto> DeleteImageAsync(int ownerId, int id, int imageId, CancellationToken ct);
    Task<DraftStatusDto> ReorderImagesAsync(int ownerId, int id, ReorderImagesRequest req, CancellationToken ct);

    Task<DraftStatusDto> SubmitAsync(int ownerId, int id, CancellationToken ct);
    Task<HousingDraftDto> GetDraftAsync(int ownerId, int id, CancellationToken ct);
    Task<HousingDraftDto?> GetCurrentDraftAsync(int ownerId, CancellationToken ct);
    Task<RoomDto> UpdateRoomAvailabilityAsync(int ownerId, int id, int roomId,
    UpdateRoomAvailabilityRequest req, CancellationToken ct);
    Task<HousingVisibilityDto> SetVisibilityAsync(int ownerId, int id, bool isVisible, CancellationToken ct);
}