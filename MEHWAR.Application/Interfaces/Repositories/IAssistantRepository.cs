using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Core.Entities;

namespace MEHWAR.Application.Interfaces.Repositories;

public interface IAssistantRepository
{
    Task<List<UniversityOptionDto>> GetUniversitiesAsync(CancellationToken cancellationToken = default);
    Task<List<AmenityOptionDto>> GetAmenitiesAsync(CancellationToken cancellationToken = default);
    Task SaveSearchLogAsync(HousingSearchLog log, CancellationToken cancellationToken = default);
}