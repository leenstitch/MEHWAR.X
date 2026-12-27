using MEHWAR.Application.DTOs.Home;
using MEHWAR.Core.Enums;
using MEHWAR.Core.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class HousingRepository : IHousingRepository
{
    private readonly ApplicationDbContext _db;

    public HousingRepository(ApplicationDbContext db) => _db = db;

    public Task<List<FeaturedHousingDto>> GetFeaturedAsync(int take, bool showPhone, CancellationToken ct)
         => _db.HousingListings
            .AsNoTracking()
            .Where(h => h.IsFeatured
                     && h.Status == ListingStatus.Active
                     && !h.IsHiddenByAdmin)
            .OrderByDescending(h => h.CreatedAt)
            .Take(take)
            .Select(h => new FeaturedHousingDto
            {
                HousingId = h.HousingId,
                Title = h.Title,
                MonthlyPrice = h.MonthlyPrice,
                MaxMonthlyPrice = h.MaxMonthlyPrice,
                GeneralAddress = h.GeneralAddress,
                CityName = h.City.Name,
                UniversityName = h.University.Name,
              //  HousingTypeName = h.HousingType.Name,
                GenderType = h.GenderType,
              //  IsFurnished = h.IsFurnished,
                IsVerified = h.IsVerified,
                ContactPhone = showPhone ? h.ContactPhone : null,
                WalkingMinutesToUniversity = h.WalkingMinutesToUniversity,
                Amenities = h.HousingAmenities
    .Select(ha => ha.Amenity.Name)
    .Take(4)
    .ToList(),
                CoverImageUrl = h.Images
                    .Where(i => i.IsCover)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault(),
                AvailableSpots = (int)h.Rooms.Sum(r => r.Capacity - r.OccupiedCount)
            })
            .ToListAsync(ct);
}