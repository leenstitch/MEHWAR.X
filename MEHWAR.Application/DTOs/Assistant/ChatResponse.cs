using MEHWAR.Application.DTOs.Home;

namespace MEHWAR.Application.DTOs.Assistant;

public record ChatResponse(
    string Reply,
    bool NeedsMoreInfo,
    HousingCriteriaDto? Criteria,
    List<HousingMatchDto>? Results
);