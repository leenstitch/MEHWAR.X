using MEHWAR.Application.DTOs.Home;

namespace MEHWAR.Core.Interfaces.Repositories;

public interface IHousingRepository
{
    Task<List<FeaturedHousingDto>> GetFeaturedAsync(int take, CancellationToken ct);
}