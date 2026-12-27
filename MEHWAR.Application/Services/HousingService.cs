using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Services;

using MEHWAR.Core.Interfaces.Repositories;


namespace MEHWAR.Infrastructure.Services;

public class HousingService : IHousingService
{
    private readonly IHousingRepository _housingRepo;

    public HousingService(IHousingRepository housingRepo) => _housingRepo = housingRepo;

    public Task<List<FeaturedHousingDto>> GetFeaturedAsync(int take, bool showPhone, CancellationToken ct)
     => _housingRepo.GetFeaturedAsync(take, showPhone, ct);
}