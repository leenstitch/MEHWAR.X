using MEHWAR.Application.DTOs.Home;
using MEHWAR.Core.Interfaces.Repositories;
using MEHWAR.Core.Interfaces.Services;

namespace MEHWAR.Infrastructure.Services;

public class ServiceListingService : IServiceListingService
{
    private readonly IServiceRepository _serviceRepo;

    public ServiceListingService(IServiceRepository serviceRepo)
        => _serviceRepo = serviceRepo;

    public Task<List<FeaturedServiceDto>> GetFeaturedAsync(
        int? categoryId, int take, CancellationToken ct)
        => _serviceRepo.GetFeaturedAsync(categoryId, take, ct);

    public Task<List<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct)
        => _serviceRepo.GetCategoriesAsync(ct);
}