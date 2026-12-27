using MEHWAR.Application.DTOs.Assistant;

namespace MEHWAR.Application.Interfaces.Services;

public interface IGeminiService
{
    Task<HousingCriteriaDto> ExtractCriteriaAsync(
        List<ChatMessageDto> messages,
        List<UniversityOptionDto> universities,
        List<AmenityOptionDto> amenities,
        CancellationToken cancellationToken = default);
}