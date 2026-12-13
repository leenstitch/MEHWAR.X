using MEHWAR.Core.Enums;

namespace MEHWAR.Core.Models;

public record DraftProgress(
    int HousingId,
    ListingStatus Status,
    bool HasDetails,
    int RoomsCount,
    int ImagesCount,
    bool HasCover,
    int AmenitiesCount,
    bool HasNotes,
    bool HasPhone);