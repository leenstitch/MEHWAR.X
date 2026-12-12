using MEHWAR.Application.DTOs.Home;


namespace MEHWAR.Core.Interfaces.Services;

public interface IServiceListingService
{
    Task<List<FeaturedServiceDto>> GetFeaturedAsync(int? categoryId, int take, CancellationToken ct);
    Task<List<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct);
}