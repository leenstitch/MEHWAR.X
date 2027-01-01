using MEHWAR.Application.DTOs.Demand;
using MEHWAR.Core.Entities;

namespace MEHWAR.Application.Interfaces.Repositories;

public interface IDemandRepository
{
    Task<List<OwnerCityDto>> GetOwnerCitiesAsync(int ownerId, CancellationToken ct);
    Task<List<HousingSearchLog>> GetCityLogsAsync(int cityId, DateTime since, CancellationToken ct);
    Task<Dictionary<int, string>> GetAmenityNamesAsync(CancellationToken ct);
}