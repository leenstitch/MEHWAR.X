using MEHWAR.Application.DTOs.Demand;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;

namespace MEHWAR.Application.Services;

public class DemandService(IDemandRepository repo, IDemandAdvisor advisor) : IDemandService
{
    private const int Days = 30;
    private const int MinSearches = 5;

    public async Task<List<CityDemandDto>> GetForOwnerAsync(int ownerId, CancellationToken ct = default)
    {
        var cities = await repo.GetOwnerCitiesAsync(ownerId, ct);   // مدن سكنات المالك فقط
        var amenities = await repo.GetAmenityNamesAsync(ct);
        var result = new List<CityDemandDto>();

        foreach (var city in cities)
        {
            var logs = await repo.GetCityLogsAsync(city.CityId, DateTime.UtcNow.AddDays(-Days), ct);
            if (logs.Count < MinSearches)
            {
                result.Add(new(city.CityId, city.Name, Days, false, [], null, false));
                continue;
            }

            var top = Count(logs, amenities);
            var ai = top.Count == 0 ? null : await advisor.SummarizeAsync(city.Name, Days, top, ct);
            var summary = ai ?? (top.Count == 0 ? null
                : $"أكثر إشي مطلوب: {top[0].Name} ({top[0].Percent}% من عمليات البحث).");

            result.Add(new(city.CityId, city.Name, Days, true, top, summary, ai is not null));
        }

        return result;
    }

    private static List<DemandItemDto> Count(List<HousingSearchLog> logs, Dictionary<int, string> amenities)
    {
        var wanted = logs.SelectMany(l =>
        {
            var names = new List<string>();
            if (l.Furnished == true) names.Add("سكن مفروش");
            if (l.Internet == true) names.Add("إنترنت ضمن الأجار");
            if (l.Water == true) names.Add("مي ضمن الأجار");
            if (l.Heating == true) names.Add("تدفئة ضمن الأجار");
            if (l.Bills == true) names.Add("فواتير ضمن الأجار");

            foreach (var part in (l.AmenityIds ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
                if (int.TryParse(part, out var id) && amenities.TryGetValue(id, out var name))
                    names.Add(name);

            return names.Distinct();
        });

        return wanted.GroupBy(n => n)
            .Select(g => new DemandItemDto(g.Key, g.Count() * 100 / logs.Count))
            .Where(i => i.Percent >= 10)
            .OrderByDescending(i => i.Percent)
            .Take(5)
            .ToList();
    }
}