using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class AssistantRepository(
    ApplicationDbContext db
) : IAssistantRepository
{
    public Task<List<UniversityOptionDto>> GetUniversitiesAsync(
        CancellationToken cancellationToken = default)
    {
        return db.Universities
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(u => new UniversityOptionDto(
                u.UniversityId,
                u.Name
            ))
            .ToListAsync(cancellationToken);
    }

    public Task<List<HousingListing>> GetListingsForComparisonAsync(
        List<int> roomIds,
        CancellationToken cancellationToken = default)
    {
        return db.HousingListings
            .AsNoTracking()
            .AsSplitQuery()

            .Include(h => h.Rooms)

            .Include(h => h.City)

            .Include(h => h.University)

            .Include(h => h.HousingType)

            .Include(h => h.HousingAmenities)
                .ThenInclude(x => x.Amenity)

            .Include(h => h.Images)

            .Where(h =>
                h.Status == ListingStatus.Active &&
                !h.IsHiddenByAdmin &&
                h.Rooms.Any(r => roomIds.Contains(r.RoomId)))

            .ToListAsync(cancellationToken);
    }
}