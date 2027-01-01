using MEHWAR.Application.DTOs.Demand;

namespace MEHWAR.Application.Interfaces.Services;

public interface IDemandService
{
    Task<List<CityDemandDto>> GetForOwnerAsync(int ownerId, CancellationToken ct = default);
}

// الـ AI الثاني: بياخد أرقام مجمعة وبيرجع ملخص
public interface IDemandAdvisor
{
    Task<string?> SummarizeAsync(string city, int days, List<DemandItemDto> top, CancellationToken ct);
}