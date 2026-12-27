using MEHWAR.Application.DTOs.SharedHousing;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Infrastructure.Repositories
{
    public class SharedHousingRepository(ApplicationDbContext db) : ISharedHousingRepository
    {
        public async Task<(List<SharedHousingListing> Items, int Total)> SearchAsync(
            SharedHousingQuery q, bool publicOnly, int? ownerId, CancellationToken ct)
        {
            var query = db.Set<SharedHousingListing>().AsNoTracking();

            if (publicOnly){
                query = query.Where(x =>x.Status == ListingStatus.Active &&!x.IsHiddenByAdmin);
            }
            else if (ownerId is null)
            {
                query = query.Where(x =>x.Status != ListingStatus.Draft);
            }
            if (ownerId is not null) query = query.Where(x => x.StudentId == ownerId);
            if (q.CityId is not null) query = query.Where(x => x.CityId == q.CityId);
            if (q.UniversityId is not null) query = query.Where(x => x.UniversityId == q.UniversityId);
            if (q.MinPrice is not null) query = query.Where(x => x.MonthlyPrice >= q.MinPrice);
            if (q.MaxPrice is not null) query = query.Where(x => x.MonthlyPrice <= q.MaxPrice);
            if (q.GenderType is not null) query = query.Where(x => x.GenderType == q.GenderType);
            if (q.IsSmoker is not null) query = query.Where(x => x.IsSmoker == q.IsSmoker);
            if (q.SleepsEarly is not null) query = query.Where(x => x.SleepsEarly == q.SleepsEarly);
            if (q.StudyYear is not null) query = query.Where(x => x.StudyYear == q.StudyYear);
            if (!string.IsNullOrWhiteSpace(q.Major))
            {
                var major = q.Major.Trim();
                query = query.Where(x => x.Major!.Contains(major));
            }
            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var term = q.Search.Trim();
                query = query.Where(x => x.Title!.Contains(term) || x.GeneralAddress!.Contains(term));
            }

            var total = await query.CountAsync(ct);
            var ordered = query.OrderByDescending(x => x.IsFeatured);
            ordered = q.Sort switch
            {
                SharedHousingSort.PriceAsc => ordered.ThenBy(x => x.MonthlyPrice),
                SharedHousingSort.PriceDesc => ordered.ThenByDescending(x => x.MonthlyPrice),
                _ => ordered.ThenByDescending(x => x.CreatedAt)
            };

            var items = await ordered.ThenByDescending(x => x.SharedHousingId)
                .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync(ct);
            return (items, total);
        }

        public Task<SharedHousingListing?> GetAsync(int id, CancellationToken ct)
            => db.Set<SharedHousingListing>().FirstOrDefaultAsync(x => x.SharedHousingId == id, ct);

        public Task<SharedHousingListing?> GetDraftAsync(int userId, CancellationToken ct)
            => db.Set<SharedHousingListing>()
                .FirstOrDefaultAsync(x => x.StudentId == userId && x.Status == ListingStatus.Draft, ct);

        public Task<bool> IsStudentAsync(int userId, CancellationToken ct)
            => db.Set<StudentProfile>().AnyAsync(x => x.UserId == userId, ct);

        public async Task<bool> CityExistsAsync(int cityId, CancellationToken ct)
            => await db.Set<City>().FindAsync([cityId], ct) is not null;

        public Task<bool> UniversityExistsAsync(int universityId, int? cityId, CancellationToken ct)
        => db.Set<University>().AnyAsync(u => u.UniversityId == universityId
            && (cityId == null || u.CityId == cityId), ct);
        public void Add(SharedHousingListing listing) => db.Set<SharedHousingListing>().Add(listing);
        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
