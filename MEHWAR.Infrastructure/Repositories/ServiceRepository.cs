using MEHWAR.Application.DTOs.Home;
using MEHWAR.Core.Enums;
using MEHWAR.Core.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly ApplicationDbContext _db;

    public ServiceRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<FeaturedServiceDto>> GetFeaturedAsync(
     int? categoryId, int take, CancellationToken ct)
    {
        var query = _db.Services
            .AsNoTracking()
            .Where(s => s.IsFeatured
                     && s.Status == ListingStatus.Active
                     && !s.IsHiddenByAdmin
                     && !s.IsHiddenByProvider);

        // بدون categoryId = كل الخدمات المميزة
        if (categoryId.HasValue)
            query = query.Where(s => s.ServiceCategoryId == categoryId.Value);

        var rows = await query
            .OrderByDescending(s => s.CreatedAt)
            .Take(take)
            .Select(s => new
            {
                s.ServiceId,
                s.Name,
                s.ServiceCategoryId,
                CategoryName = s.ServiceCategory.Name,
                CityName = s.City.Name,
                s.Address,
                s.WorkingHours,
                s.OpenTime,
                s.CloseTime,
                s.ContactPhone,
                s.ImageUrl,
                s.IsVerified,
                s.Tags
            })
            .ToListAsync(ct);

        return rows.Select(s => new FeaturedServiceDto
        {
            ServiceId = s.ServiceId,
            Name = s.Name,
            ServiceCategoryId = s.ServiceCategoryId,
            CategoryName = s.CategoryName,
            CityName = s.CityName,
            Address = s.Address,
            WorkingHours = s.WorkingHours,
            OpenTime = s.OpenTime,
            CloseTime = s.CloseTime,
            ContactPhone = s.ContactPhone,
            ImageUrl = s.ImageUrl,
            IsVerified = s.IsVerified,
            Tags = string.IsNullOrWhiteSpace(s.Tags)
                ? new List<string>()
                : s.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
        }).ToList();
    }

    public Task<List<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct)
        => _db.ServiceCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ServiceCategoryDto
            {
                ServiceCategoryId = c.ServiceCategoryId,
                Name = c.Name
            })
            .ToListAsync(ct);
}