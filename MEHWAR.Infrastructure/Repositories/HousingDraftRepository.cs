using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Core.Interfaces.Repositories;
using MEHWAR.Core.Models;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class HousingDraftRepository : IHousingDraftRepository
{
    private readonly ApplicationDbContext _db;

    public HousingDraftRepository(ApplicationDbContext db) => _db = db;

    // ---------- السكن ----------
    public Task<HousingListing?> GetByIdAsync(int id, CancellationToken ct)
        => _db.HousingListings.FirstOrDefaultAsync(x => x.HousingId == id, ct);

    public Task<HousingListing?> GetFullAsync(int id, int ownerId, CancellationToken ct)
        => _db.HousingListings
            .AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.Rooms)
            .Include(x => x.HousingAmenities)
            .Include(x => x.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.HousingId == id && x.OwnerId == ownerId, ct);

    public Task<int?> GetLatestDraftIdAsync(int ownerId, CancellationToken ct)
        => _db.HousingListings
            .AsNoTracking()
            .Where(x => x.OwnerId == ownerId && x.Status == ListingStatus.Draft)
            .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
            .Select(x => (int?)x.HousingId)
            .FirstOrDefaultAsync(ct);

    public void Add(HousingListing housing) => _db.HousingListings.Add(housing);

    // ---------- القيم المرجعية ----------
    public Task<bool> CityExistsAsync(int cityId, CancellationToken ct)
        => _db.Set<City>().AnyAsync(c => c.CityId == cityId, ct);

    public Task<bool> UniversityExistsAsync(int universityId, int? cityId, CancellationToken ct)
     => _db.Set<University>().AnyAsync(u => u.UniversityId == universityId
         && (cityId == null || u.CityId == cityId), ct);

    public Task<bool> HousingTypeExistsAsync(int housingTypeId, CancellationToken ct)
        => _db.Set<HousingType>().AnyAsync(t => t.HousingTypeId == housingTypeId, ct);

    // ---------- العمارة ----------
    public Task<HousingDetails?> GetDetailsAsync(int housingId, CancellationToken ct)
        => _db.Set<HousingDetails>().FirstOrDefaultAsync(x => x.HousingId == housingId, ct);

    public void AddDetails(HousingDetails details) => _db.Set<HousingDetails>().Add(details);

    // ---------- الغرف ----------
    public Task<List<HousingRoom>> GetRoomsAsync(int housingId, CancellationToken ct)
        => _db.Set<HousingRoom>().Where(r => r.HousingId == housingId).ToListAsync(ct);

    public void RemoveRooms(IEnumerable<HousingRoom> rooms) => _db.Set<HousingRoom>().RemoveRange(rooms);

    public void AddRooms(IEnumerable<HousingRoom> rooms) => _db.Set<HousingRoom>().AddRange(rooms);

    // ---------- التجهيزات ----------
    public Task<int> CountExistingAmenitiesAsync(IReadOnlyCollection<int> amenityIds, CancellationToken ct)
        => _db.Set<Amenity>().CountAsync(a => amenityIds.Contains(a.AmenityId), ct);

    public Task<List<HousingAmenity>> GetHousingAmenitiesAsync(int housingId, CancellationToken ct)
        => _db.Set<HousingAmenity>().Where(x => x.HousingId == housingId).ToListAsync(ct);

    public void RemoveHousingAmenities(IEnumerable<HousingAmenity> items)
        => _db.Set<HousingAmenity>().RemoveRange(items);

    public void AddHousingAmenities(IEnumerable<HousingAmenity> items)
        => _db.Set<HousingAmenity>().AddRange(items);

    // ---------- الصور ----------
    public Task<List<HousingImage>> GetImagesAsync(int housingId, CancellationToken ct)
        => _db.Set<HousingImage>().Where(i => i.HousingId == housingId).ToListAsync(ct);

    public void AddImage(HousingImage image) => _db.Set<HousingImage>().Add(image);

    public void RemoveImage(HousingImage image) => _db.Set<HousingImage>().Remove(image);

    // ---------- التقدم ----------
    public Task<DraftProgress?> GetProgressAsync(int housingId, CancellationToken ct)
        => _db.HousingListings
            .AsNoTracking()
            .Where(x => x.HousingId == housingId)
            .Select(x => new DraftProgress(
                x.HousingId,
                x.Status,
                x.Details != null,
                x.Rooms.Count,
                x.Images.Count,
                x.Images.Any(i => i.IsCover),
                x.HousingAmenities.Count,
                x.Notes != null && x.Notes != "",
                x.ContactPhone != null && x.ContactPhone != ""))
            .FirstOrDefaultAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}