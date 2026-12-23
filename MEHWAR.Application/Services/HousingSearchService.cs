using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;

namespace MEHWAR.Application.Services;

public class HousingSearchService(
    IHousingSearchRepository repo
) : IHousingSearchService
{
    public async Task<List<HousingMatchDto>> SearchAsync(
        HousingSearchDto q)
    {
        var listings = await repo.GetCandidatesAsync(
            q.UniversityId,
            q.Gender
        );

        var results = new List<HousingMatchDto>();

        foreach (var housing in listings)
        {
            foreach (var room in housing.Rooms)
            {
                if (!IsAvailable(room, q.WholeRoom))
                    continue;

                var price = CalculateStudentPrice(
                    room,
                    q.WholeRoom
                );

                // الميزانية هي أقصى مبلغ سيدفعه الطالب.
                if (price > q.MaxPrice)
                    continue;

                var match = Score(housing, room, q, price);

                results.Add(match);
            }
        }

        // أفضل غرفة واحدة من كل إعلان سكن.
        return results
            .GroupBy(x => x.HousingId)
            .Select(g => g
                .OrderByDescending(x => x.MatchPercent)
                .ThenBy(x => x.Price)
                .First())
            .OrderByDescending(x => x.MatchPercent)
            .ThenBy(x => x.Price)
            .Take(5)
            .ToList();
    }

    private static bool IsAvailable(
        HousingRoom room,
        bool wholeRoom)
    {
        if (room.Capacity is null or <= 0)
            return false;

        var occupied = room.OccupiedCount ?? 0;

        // الغرفة محجوزة بالكامل مسبقاً.
        if (room.IsReservedAsWhole)
            return false;

        if (wholeRoom)
        {
            // حجز الغرفة كاملة يحتاج أن تكون فارغة.
            return occupied == 0;
        }

        // الحجز المشترك يحتاج مكاناً شاغراً.
        return room.AvailableSpots > 0;
    }

    private static decimal CalculateStudentPrice(
        HousingRoom room,
        bool wholeRoom)
    {
        if (wholeRoom)
            return room.MonthlyPrice;

        return Math.Round(
            room.MonthlyPrice / room.Capacity!.Value,
            2
        );
    }

    private static HousingMatchDto Score(
        HousingListing h,
        HousingRoom r,
        HousingSearchDto q,
        decimal studentPrice)
    {
        var pros = new List<string>();
        var cons = new List<string>();

        double earned = 0;
        double total = 0;

        void Check(
            double weight,
            double ratio,
            string pro,
            string con)
        {
            total += weight;
            earned += weight * ratio;

            if (ratio >= 1)
                pros.Add(pro);
            else
                cons.Add(con);
        }

        // 1. السعر
        // جميع النتائج ضمن الميزانية، ونفضل الأقل تكلفة.
        var priceRatio = q.MaxPrice <= 0
            ? 0
            : (double)(q.MaxPrice - studentPrice) /
              (double)q.MaxPrice;

        priceRatio = Math.Clamp(priceRatio, 0, 1);

        Check(
            40,
            priceRatio,
            "السعر أقل من ميزانيتك",
            "السعر قريب من الحد الأعلى لميزانيتك"
        );

        // 2. المسافة
        if (q.MaxWalkingMinutes.HasValue)
        {
            if (h.WalkingMinutesToUniversity.HasValue)
            {
                var minutes = h.WalkingMinutesToUniversity.Value;

                var ratio = minutes <= q.MaxWalkingMinutes.Value
                    ? 1
                    : Math.Max(
                        0,
                        1 - (minutes - q.MaxWalkingMinutes.Value) / 20.0
                    );

                Check(
                    20,
                    ratio,
                    $"{minutes} دقيقة مشي للجامعة",
                    $"المسافة {minutes} دقيقة مشي، وهي أبعد من تفضيلك"
                );
            }
        }

        // 3. الأثاث
        if (q.Furnished.HasValue)
        {
            var matches = h.IsFurnished == q.Furnished.Value;

            Check(
                10,
                matches ? 1 : 0,
                q.Furnished.Value
                    ? "السكن مفروش"
                    : "السكن غير مفروش",
                q.Furnished.Value
                    ? "السكن غير مفروش"
                    : "السكن مفروش"
            );
        }

        // 4. الإنترنت
        if (q.Internet.HasValue)
        {
            var matches = h.IncludesInternet == q.Internet.Value;

            Check(
                5,
                matches ? 1 : 0,
                q.Internet.Value
                    ? "الإنترنت مشمول"
                    : "الإنترنت غير مشمول",
                q.Internet.Value
                    ? "الإنترنت غير مشمول"
                    : "الإنترنت مشمول"
            );
        }

        // 5. الماء
        if (q.Water.HasValue)
        {
            var matches = h.IncludesWater == q.Water.Value;

            Check(
                5,
                matches ? 1 : 0,
                q.Water.Value
                    ? "الماء مشمول"
                    : "الماء غير مشمول",
                q.Water.Value
                    ? "الماء غير مشمول"
                    : "الماء مشمول"
            );
        }

        // 6. التدفئة
        if (q.Heating.HasValue)
        {
            var matches = h.IncludesHeating == q.Heating.Value;

            Check(
                5,
                matches ? 1 : 0,
                q.Heating.Value
                    ? "التدفئة مشمولة"
                    : "التدفئة غير مشمولة",
                q.Heating.Value
                    ? "التدفئة غير مشمولة"
                    : "التدفئة مشمولة"
            );
        }

        // 7. الفواتير
        if (q.Bills.HasValue)
        {
            var matches = h.IncludesBills == q.Bills.Value;

            Check(
                5,
                matches ? 1 : 0,
                q.Bills.Value
                    ? "الفواتير مشمولة"
                    : "الفواتير غير مشمولة",
                q.Bills.Value
                    ? "الفواتير غير مشمولة"
                    : "الفواتير مشمولة"
            );
        }

        // 8. التوثيق
        Check(
            10,
            h.IsVerified ? 1 : 0,
            "السكن موثّق",
            "السكن غير موثّق"
        );

        var percentage = total == 0
            ? 0
            : (int)Math.Round(earned / total * 100);

        var amenities = h.HousingAmenities
            .Where(x => x.Amenity != null)
            .Select(x => x.Amenity.Name)
            .Distinct()
            .ToList();

        var coverImage = h.Images
            .FirstOrDefault(x => x.IsCover)?.ImageUrl
            ?? h.Images
                .OrderBy(x => x.DisplayOrder)
                .FirstOrDefault()?.ImageUrl;

        return new HousingMatchDto(
            h.HousingId,
            r.RoomId,
            h.Title,
            studentPrice,
            r.MonthlyPrice,
            r.Capacity!.Value,
            r.AvailableSpots,
            percentage,
            h.WalkingMinutesToUniversity,
            h.City?.Name,
            h.University?.Name,
            h.HousingType?.Name,
            h.IsFurnished,
            h.IncludesInternet,
            h.IncludesWater,
            h.IncludesHeating,
            h.IncludesBills,
            h.IsVerified,
            coverImage,
            amenities,
            pros,
            cons
        );
    }
}