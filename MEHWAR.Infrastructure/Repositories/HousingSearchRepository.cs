using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class HousingSearchRepository(ApplicationDbContext db)
    : IHousingSearchRepository
{
    public Task<List<HousingListing>> GetCandidatesAsync(
        int universityId,
        GenderType gender)
    {
        return db.HousingListings
            .AsNoTracking()
            .AsSplitQuery()

            .Include(h => h.Rooms)

            .Include(h => h.Details)

            .Include(h => h.City)

            .Include(h => h.University)

            .Include(h => h.HousingType)

            .Include(h => h.HousingAmenities)
                .ThenInclude(ha => ha.Amenity)

            .Include(h => h.Images)

            .Where(h =>
                h.UniversityId == universityId &&
                h.GenderType == gender &&
                h.Status == ListingStatus.Active &&
                !h.IsHiddenByAdmin)

            .ToListAsync();
    }
}