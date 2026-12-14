using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.Home;


namespace MEHWAR.Application.Interfaces.Services;

public interface IHousingBrowseService
{
    Task<PagedResult<HousingListItemDto>> GetAllAsync(
        HousingFilterRequest filter, int? currentUserId, CancellationToken ct);

    Task<List<HousingListItemDto>> GetMineAsync(int ownerId, CancellationToken ct);
    Task<HousingFullDto?> GetByIdAsync(int id, int? currentUserId, CancellationToken ct);
}