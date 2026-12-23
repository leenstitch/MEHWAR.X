using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Core.Entities;

namespace MEHWAR.Application.Interfaces.Repositories;

public interface IAssistantRepository
{
    Task<List<UniversityOptionDto>> GetUniversitiesAsync(
        CancellationToken cancellationToken = default
    );

    Task<List<HousingListing>> GetListingsForComparisonAsync(
        List<int> roomIds,
        CancellationToken cancellationToken = default
    );
}