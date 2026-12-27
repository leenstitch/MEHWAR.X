using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;

namespace MEHWAR.Application.Services;

public class HousingSearchService(IHousingSearchRepository repo) : IHousingSearchService
{
    public async Task<List<HousingMatchDto>> SearchAsync(HousingSearchDto q)
    {
        var places = Math.Clamp(q.PlacesCount, 1, 10);
        var listings = await repo.GetCandidatesAsync(q.UniversityId, q.Gender);
        var results = new List<HousingMatchDto>();

        foreach (var h in listings)
        {
            var rooms = Allocate(h, q, places);
            if (rooms is null) continue;

            var total = rooms.Sum(r => r.Cost);
            var perPerson = Math.Round(total / places, 2);
            if (perPerson > q.MaxPrice) continue;

            results.Add(Score(h, q, rooms, perPerson, total));
        }

        return results
            .OrderByDescending(x => x.MatchPercent)
            .ThenBy(x => x.TotalPrice)
            .Take(5)
            .ToList();
    }

    // أرخص توزيع للأماكن على غرف السكن، أو null إذا ما بيكفي
    private static List<RoomAllocationDto>? Allocate(HousingListing h, HousingSearchDto q, int places)
    {
        if (q.RoomsCount > places) return null;
        var maxRooms = q.RoomsCount ?? places;

        // best[عدد الغرف, عدد الأماكن]
        var best = new (decimal Cost, List<RoomAllocationDto> Rooms)?[maxRooms + 1, places + 1];
        best[0, 0] = (0, new());

        foreach (var room in h.Rooms)
        {
            var capacity = room.Capacity ?? 0;
            var free = room.AvailableSpots;

            if (capacity <= 0 || free <= 0 || room.MonthlyPrice <= 0) continue;
            if (q.WholeRoom && (room.OccupiedCount ?? 0) > 0) continue;
            if (!q.WholeRoom && room.MonthlyPrice > q.MaxPrice) continue;

            for (var k = maxRooms - 1; k >= 0; k--)
                for (var p = places - 1; p >= 0; p--)
                {
                    if (best[k, p] is not { } current) continue;

                    for (var x = 1; x <= Math.Min(free, places - p); x++)
                    {
                        var cost = room.MonthlyPrice * (q.WholeRoom ? capacity : x);
                        var newCost = current.Cost + cost;
                        if (best[k + 1, p + x] is { } old && old.Cost <= newCost) continue;

                        best[k + 1, p + x] = (newCost, new(current.Rooms)
                    {
                        new(room.RoomId, room.RoomName, x, capacity, free, room.MonthlyPrice, cost)
                    });
                    }
                }
        }

        if (q.RoomsCount is { } wanted)
            return wanted > 0 ? best[wanted, places]?.Rooms : null;

        return Enumerable.Range(1, maxRooms)
            .Where(k => best[k, places] is not null)
            .OrderBy(k => best[k, places]!.Value.Cost)
            .ThenBy(k => k)
            .Select(k => best[k, places]!.Value.Rooms)
            .FirstOrDefault();
    }

    private static HousingMatchDto Score(HousingListing h, HousingSearchDto q,
        List<RoomAllocationDto> rooms, decimal perPerson, decimal total)
    {
        var pros = new List<string>();
        var cons = new List<string>();
        double earned = 0, max = 0;

        void Add(double weight, double ratio) { max += weight; earned += weight * ratio; }

        void Feature(double weight, bool? wanted, bool actual, string name)
        {
            if (wanted is null) return;
            var ok = wanted == actual;
            Add(weight, ok ? 1 : 0);
            (ok ? pros : cons).Add($"{name}: {(actual ? "متوفر" : "غير متوفر")}");
        }

        // السعر
        var used = q.MaxPrice > 0 ? (double)(perPerson / q.MaxPrice) : 1;
        Add(40, Math.Clamp(1 - used / 2, 0, 1));
        if (used <= 0.85) pros.Add("السعر أقل من ميزانيتك");
        else cons.Add("السعر قريب من حد ميزانيتك");

        // المسافة
        if (q.MaxWalkingMinutes is { } limit && h.WalkingMinutesToUniversity is { } minutes)
        {
            Add(20, minutes <= limit ? 1 : Math.Max(0, 1 - (minutes - limit) / 20.0));
            (minutes <= limit ? pros : cons).Add($"{minutes} دقيقة مشي للجامعة");
        }

        Feature(10, q.Furnished, h.IsFurnished, "الأثاث");
        Feature(5, q.Internet, h.IncludesInternet, "الإنترنت");
        Feature(5, q.Water, h.IncludesWater, "الماء");
        Feature(5, q.Heating, h.IncludesHeating, "التدفئة");
        Feature(5, q.Bills, h.IncludesBills, "الفواتير");

        // التجهيزات المطلوبة
        if (q.AmenityIds is { Count: > 0 } wantedIds)
        {
            var found = h.HousingAmenities.Where(a => wantedIds.Contains(a.AmenityId)).ToList();
            Add(20, (double)found.Count / wantedIds.Count);
            pros.AddRange(found.Select(a => $"فيه {a.Amenity.Name}"));
            if (found.Count < wantedIds.Count)
                cons.Add($"ناقصه {wantedIds.Count - found.Count} من التجهيزات اللي طلبتها");
        }

        Add(10, h.IsVerified ? 1 : 0);
        (h.IsVerified ? pros : cons).Add(h.IsVerified ? "السكن موثّق" : "السكن غير موثّق");

        var cover = h.Images.FirstOrDefault(i => i.IsCover)?.ImageUrl
            ?? h.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImageUrl;

        return new HousingMatchDto(
            h.HousingId, h.Title, perPerson, total, rooms,
            (int)Math.Round(earned / max * 100), h.WalkingMinutesToUniversity,
            h.City?.Name, h.University?.Name, h.HousingType?.Name,
            h.IsFurnished, h.IncludesInternet, h.IncludesWater,
            h.IncludesHeating, h.IncludesBills, h.IsVerified, cover,
            h.HousingAmenities.Select(a => a.Amenity.Name).Distinct().ToList(),
            pros, cons);
    }
}