using MEHWARX_SAYAAF.Models.Enums;

namespace MEHWARX_SAYAAF.Models;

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