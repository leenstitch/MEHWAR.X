using MEHWAR.Application.DTOs.Assistant;

namespace MEHWAR.Application.Interfaces.Services;

public interface IAssistantService
{
    Task<ChatResponse> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default
    );

    Task<HousingComparisonDto> CompareAsync(
        HousingComparisonRequest request,
        CancellationToken cancellationToken = default
    );
}