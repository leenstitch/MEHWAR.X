using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.Home;


namespace MEHWAR.Core.Interfaces.Repositories;

public interface IHousingBrowseRepository
{
    Task<PagedResult<HousingListItemDto>> GetAllAsync(
        HousingFilterRequest filter, int? currentUserId, CancellationToken ct);

    Task<List<HousingListItemDto>> GetByOwnerAsync(int ownerId, CancellationToken ct);
    Task<HousingFullDto?> GetByIdAsync(int id, int? currentUserId, CancellationToken ct);
}