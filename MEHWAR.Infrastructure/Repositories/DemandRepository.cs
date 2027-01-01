using MEHWAR.Application.DTOs.Demand;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class DemandRepository(ApplicationDbContext db) : IDemandRepository
{
    public Task<List<OwnerCityDto>> GetOwnerCitiesAsync(int ownerId, CancellationToken ct)
        => db.Cities.AsNoTracking()
            .Where(c => db.HousingListings.Any(h =>
                h.CityId == c.CityId && h.OwnerId == ownerId && h.Status != ListingStatus.Draft))
            .Select(c => new OwnerCityDto(c.CityId, c.Name))
            .ToListAsync(ct);

    // مدينة البحث = مدينة الجامعة اللي اختارها الطالب
    public Task<List<HousingSearchLog>> GetCityLogsAsync(int cityId, DateTime since, CancellationToken ct)
        => db.HousingSearchLogs.AsNoTracking()
            .Where(l => l.CreatedAt >= since &&
                        db.Universities.Any(u => u.UniversityId == l.UniversityId && u.CityId == cityId))
            .ToListAsync(ct);

    public Task<Dictionary<int, string>> GetAmenityNamesAsync(CancellationToken ct)
        => db.Amenities.AsNoTracking().ToDictionaryAsync(a => a.AmenityId, a => a.Name, ct);
}