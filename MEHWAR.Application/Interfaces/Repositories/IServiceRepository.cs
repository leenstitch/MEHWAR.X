using MEHWAR.Application.DTOs.Home;


namespace MEHWAR.Core.Interfaces.Repositories;

public interface IServiceRepository
{
    Task<List<FeaturedServiceDto>> GetFeaturedAsync(int? categoryId, int take, CancellationToken ct);
    Task<List<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct);
}