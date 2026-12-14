using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.Home;

using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Interfaces.Repositories;

namespace MEHWAR.Infrastructure.Services;

public class HousingBrowseService : IHousingBrowseService
{
    private readonly IHousingBrowseRepository _repo;

    public HousingBrowseService(IHousingBrowseRepository repo) => _repo = repo;

    public Task<PagedResult<HousingListItemDto>> GetAllAsync(
        HousingFilterRequest filter, int? currentUserId, CancellationToken ct)
        => _repo.GetAllAsync(filter, currentUserId, ct);

    public Task<List<HousingListItemDto>> GetMineAsync(int ownerId, CancellationToken ct)
        => _repo.GetByOwnerAsync(ownerId, ct);

    public Task<HousingFullDto?> GetByIdAsync(int id, int? currentUserId, CancellationToken ct)
    => _repo.GetByIdAsync(id, currentUserId, ct);
}