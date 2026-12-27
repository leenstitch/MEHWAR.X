using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.Home;

using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Core.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MEHWAR.Infrastructure.Repositories;

public class HousingBrowseRepository : IHousingBrowseRepository
{
    private readonly ApplicationDbContext _db;

    public HousingBrowseRepository(ApplicationDbContext db) => _db = db;

    // ---------- كل سكنات الموقع (الظاهرة فقط) ----------
    public async Task<PagedResult<HousingListItemDto>> GetAllAsync(
        HousingFilterRequest f, int? currentUserId, CancellationToken ct)
    {
        var query = _db.HousingListings
            .AsNoTracking()
            .Where(h => h.Status == ListingStatus.Active && !h.IsHiddenByAdmin);

        if (f.UniversityId.HasValue)
            query = query.Where(h => h.UniversityId == f.UniversityId.Value);

        if (f.MinPrice.HasValue || f.MaxPrice.HasValue)
            query = query.Where(h => h.Rooms.Any(r =>
                (f.MinPrice == null || r.MonthlyPrice >= f.MinPrice) &&
                (f.MaxPrice == null || r.MonthlyPrice <= f.MaxPrice)));

        // السكنات بدون وقت مشي بتطلع من النتائج لما تفعّل فلتر وقت المشي
        if (f.MinWalkingMinutes.HasValue)
            query = query.Where(h => h.WalkingMinutesToUniversity >= f.MinWalkingMinutes.Value);
        if (f.MaxWalkingMinutes.HasValue)
            query = query.Where(h => h.WalkingMinutesToUniversity <= f.MaxWalkingMinutes.Value);

        if (f.HousingTypeId.HasValue)
            query = query.Where(h => h.HousingTypeId == f.HousingTypeId.Value);
        if (f.GenderType.HasValue)
            query = query.Where(h => h.GenderType == f.GenderType.Value);

        if (f.IncludesBills == true) query = query.Where(h => h.IncludesBills);
        if (f.IncludesWater == true) query = query.Where(h => h.IncludesWater);
        if (f.IncludesInternet == true) query = query.Where(h => h.IncludesInternet);
        if (f.IncludesHeating == true) query = query.Where(h => h.IncludesHeating);

        if (f.IsVerified.HasValue)
            query = query.Where(h => h.IsVerified == f.IsVerified.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(h => h.IsFeatured)
            .ThenByDescending(h => h.IsVerified)
            .ThenByDescending(h => h.CreatedAt)
            .ThenByDescending(h => h.HousingId)
            .Skip((f.Page - 1) * f.PageSize)
            .Take(f.PageSize)
            .Select(ToListItem(currentUserId ?? 0))
            .ToListAsync(ct);

        return new PagedResult<HousingListItemDto>(
     items,
     f.Page,
     f.PageSize,
     total);
    }

    // ---------- سكنات المستخدم (ظاهرة + مخفية منه + مخفية من الأدمن، بدون المسودات) ----------
    public Task<List<HousingListItemDto>> GetByOwnerAsync(int ownerId, CancellationToken ct)
        => _db.HousingListings
            .AsNoTracking()
            .Where(h => h.OwnerId == ownerId && h.Status != ListingStatus.Draft)
            .OrderByDescending(h => h.CreatedAt)
            .Select(ToListItem(ownerId))
            .ToListAsync(ct);

    // ---------- الـ projection المشترك ----------
    private static Expression<Func<HousingListing, HousingListItemDto>> ToListItem(int userId)
        => h => new HousingListItemDto
        {
            HousingId = h.HousingId,
            Title = h.Title,
            MonthlyPrice = h.MonthlyPrice,
            MaxMonthlyPrice = h.MaxMonthlyPrice,
            GeneralAddress = h.GeneralAddress,
            CityName = h.City.Name,
            UniversityName = h.University.Name,
            HousingTypeId = h.HousingTypeId,
            HousingTypeName = h.HousingType.Name,
            GenderType = h.GenderType,
            IsFurnished = h.IsFurnished,
            IsVerified = h.IsVerified,
            IsFeatured = h.IsFeatured,
            CoverImageUrl = h.Images
                .Where(i => i.IsCover)
                .Select(i => i.ImageUrl)
                .FirstOrDefault(),
            AvailableSpots = (int)h.Rooms.Sum(r => r.Capacity - r.OccupiedCount),
            WalkingMinutesToUniversity = h.WalkingMinutesToUniversity,
            ContactPhone = userId == 0 ? "" : h.ContactPhone ?? "",
            IncludesBills = h.IncludesBills,
            IncludesWater = h.IncludesWater,
            IncludesInternet = h.IncludesInternet,
            IncludesHeating = h.IncludesHeating,
            IsOwner = h.OwnerId == userId,
            CanEdit = h.OwnerId == userId && !h.IsVerified,
            Status = h.Status,
            ImagesCount = h.Images.Count,
            AvailableFrom = h.AvailableFrom,
            AreaSqm = h.Details != null ? h.Details.AreaSqm : null,
            TotalCapacity = (int)h.Rooms.Sum(r => r.Capacity),
            IsHiddenByAdmin = h.IsHiddenByAdmin
            
        };

    // ---------- تفاصيل سكن واحد ----------
    public async Task<HousingFullDto?> GetByIdAsync(int id, int? currentUserId, CancellationToken ct)
    {
        var uid = currentUserId ?? 0;

        // الظهور: صاحب السكن بيشوف إعلانه دايماً، والباقي بس الظاهر. المسودات لا.
        var h = await _db.HousingListings
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.City)
            .Include(x => x.University)
            .Include(x => x.HousingType)
            .Include(x => x.Details)
            .Include(x => x.Rooms)
            .Include(x => x.Images)
            .Include(x => x.HousingAmenities).ThenInclude(ha => ha.Amenity)
            .Where(x => x.HousingId == id
                     && x.Status != ListingStatus.Draft
                     && (x.OwnerId == uid
                         || (x.Status == ListingStatus.Active && !x.IsHiddenByAdmin)))
            .FirstOrDefaultAsync(ct);

        if (h == null) return null;

        var isOwner = h.OwnerId == uid;
        var rooms = h.Rooms.OrderBy(r => r.RoomId).ToList();

        return new HousingFullDto
        {
            HousingId = h.HousingId,
            Title = h.Title,
            Notes = h.Notes,
            MonthlyPrice = h.MonthlyPrice,
            MaxMonthlyPrice = h.MaxMonthlyPrice,
            AvailableFrom = h.AvailableFrom,
            GenderType = h.GenderType,
            IsFurnished = h.IsFurnished,
            WalkingMinutesToUniversity = h.WalkingMinutesToUniversity,
            CityId = h.CityId,
            CityName = h.City.Name,
            UniversityId = h.UniversityId,
            UniversityName = h.University.Name,
            GeneralAddress = h.GeneralAddress,
            HousingTypeId = h.HousingTypeId,
            HousingTypeName = h.HousingType.Name,
            IncludesBills = h.IncludesBills,
            IncludesWater = h.IncludesWater,
            IncludesInternet = h.IncludesInternet,
            IncludesHeating = h.IncludesHeating,
            ContactPhone = uid == 0 ? "" : h.ContactPhone ?? "",
            IsVerified = h.IsVerified,
            IsFeatured = h.IsFeatured,
            CreatedAt = h.CreatedAt,
            Building = h.Details == null ? null : new SaveBuildingRequest
            {
                YearBuilt = h.Details.YearBuilt,
                AreaSqm = h.Details.AreaSqm ?? 0,
                UnitFloorNumber = h.Details.UnitFloorNumber,
                BuildingFloorsCount = h.Details.BuildingFloorsCount,
                BuildingApartmentsCount = h.Details.BuildingApartmentsCount,
                BathroomsCount = h.Details.BathroomsCount,
                LivingRoomsCount = h.Details.LivingRoomsCount,
                HasElevator = h.Details.HasElevator,
                HasParking = h.Details.HasParking,
                HasSecurity = h.Details.HasSecurity
            },
            Rooms = rooms.Select(r => new RoomDto
            {
                RoomId = r.RoomId,
                RoomName = r.RoomName,
                Capacity = r.Capacity,
                AvailableSpots = r.AvailableSpots,
                IsReservedAsWhole = r.IsReservedAsWhole,
                BedsCount = r.BedsCount,
                WardrobesCount = r.WardrobesCount,
                DesksCount = r.DesksCount,
                DeskChairsCount = r.DeskChairsCount,
                ClothesRacksCount = r.ClothesRacksCount,
                NightstandsCount = r.NightstandsCount,
                HasPrivateBathroom = r.HasPrivateBathroom,
                HasWindow = r.HasWindow,
                HasBalcony = r.HasBalcony,
                HasAC = r.HasAC,
                HasHeating = r.HasHeating,
               
                MonthlyPrice = r.MonthlyPrice
            }).ToList(),
            TotalAvailableSpots = rooms.Sum(r => r.AvailableSpots),
            Amenities = h.HousingAmenities
                .Select(ha => new AmenityDto { AmenityId = ha.AmenityId, Name = ha.Amenity.Name })
                .OrderBy(a => a.AmenityId)
                .ToList(),
            Images = h.Images
                .OrderBy(i => i.DisplayOrder)
                .Select(i => new HousingImageDto
                {
                    ImageId = i.ImageId,
                    ImageUrl = i.ImageUrl,
                    IsCover = i.IsCover,
                    DisplayOrder = i.DisplayOrder
                }).ToList(),
            IsOwner = isOwner,
            CanEdit = isOwner && !h.IsVerified,
            Status = h.Status,
            IsHiddenByAdmin = h.IsHiddenByAdmin
        };
    }
}