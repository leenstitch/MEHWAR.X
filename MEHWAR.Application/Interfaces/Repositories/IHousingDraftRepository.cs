using MEHWAR.Core.Entities;
using MEHWAR.Core.Models;

namespace MEHWAR.Core.Interfaces.Repositories;

public interface IHousingDraftRepository
{
    // السكن
    Task<HousingListing?> GetByIdAsync(int id, CancellationToken ct);                    // مع tracking للتعديل
    Task<HousingListing?> GetFullAsync(int id, int ownerId, CancellationToken ct);       // للقراءة مع كل العلاقات
    Task<int?> GetLatestDraftIdAsync(int ownerId, CancellationToken ct);                 // آخر مسودة للمستخدم
    void Add(HousingListing housing);

    // التحقق من وجود القيم المرجعية
    Task<bool> CityExistsAsync(int cityId, CancellationToken ct);
    Task<bool> UniversityExistsAsync(int universityId, int? cityId, CancellationToken ct);
    Task<bool> HousingTypeExistsAsync(int housingTypeId, CancellationToken ct);

    // العمارة
    Task<HousingDetails?> GetDetailsAsync(int housingId, CancellationToken ct);
    void AddDetails(HousingDetails details);

    // الغرف
    Task<List<HousingRoom>> GetRoomsAsync(int housingId, CancellationToken ct);
    void RemoveRooms(IEnumerable<HousingRoom> rooms);
    void AddRooms(IEnumerable<HousingRoom> rooms);

    // التجهيزات
    Task<int> CountExistingAmenitiesAsync(IReadOnlyCollection<int> amenityIds, CancellationToken ct);
    Task<List<HousingAmenity>> GetHousingAmenitiesAsync(int housingId, CancellationToken ct);
    void RemoveHousingAmenities(IEnumerable<HousingAmenity> items);
    void AddHousingAmenities(IEnumerable<HousingAmenity> items);

    // الصور
    Task<List<HousingImage>> GetImagesAsync(int housingId, CancellationToken ct);
    void AddImage(HousingImage image);
    void RemoveImage(HousingImage image);

    // التقدم
    Task<DraftProgress?> GetProgressAsync(int housingId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);

}