using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Enums;

namespace MEHWAR.Application.Services;

public class AssistantService(
    IGeminiService gemini,
    IAssistantRepository assistantRepository,
    IHousingSearchService housingSearch
) : IAssistantService
{
    public async Task<ChatResponse> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateMessages(request);

        var universities =
            await assistantRepository.GetUniversitiesAsync(
                cancellationToken
            );

        var criteria = await gemini.ExtractCriteriaAsync(
            request.Messages,
            universities,
            cancellationToken
        );

        var missing = GetMissingInformation(
            criteria,
            universities
        );

        if (missing.Count > 0)
        {
            return new ChatResponse(
                string.Join("\n", missing),
                true,
                criteria,
                null
            );
        }

        var gender = criteria.Gender == "female"
            ? GenderType.Female
            : GenderType.Male;

        var searchRequest = new HousingSearchDto(
            criteria.UniversityId!.Value,
            gender,
            criteria.MaxPrice!.Value,
            criteria.WholeRoom!.Value,
            criteria.MaxWalkingMinutes,
            criteria.Furnished,
            criteria.Internet,
            criteria.Water,
            criteria.Heating,
            criteria.Bills
        );

        var results = await housingSearch.SearchAsync(searchRequest);

        var reply = results.Count > 0
            ? "لقيتلك السكنات الأقرب لمواصفاتك. رتبتها حسب نسبة التطابق."
            : "ما لقيت سكن متاح ضمن ميزانيتك ومواصفاتك حالياً.";

        return new ChatResponse(
            reply,
            false,
            criteria,
            results
        );
    }

    public async Task<HousingComparisonDto> CompareAsync(
        HousingComparisonRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Rooms is null ||
            request.Rooms.Count < 2 ||
            request.Rooms.Count > 3)
        {
            throw new ArgumentException(
                "Choose between 2 and 3 rooms to compare."
            );
        }

        if (request.Rooms
            .Select(x => x.RoomId)
            .Distinct()
            .Count() != request.Rooms.Count)
        {
            throw new ArgumentException(
                "Duplicate rooms are not allowed."
            );
        }

        var roomIds = request.Rooms
            .Select(x => x.RoomId)
            .ToList();

        var listings =
            await assistantRepository.GetListingsForComparisonAsync(
                roomIds,
                cancellationToken
            );

        var items = new List<HousingComparisonItemDto>();

        foreach (var selected in request.Rooms)
        {
            var housing = listings.FirstOrDefault(
                h => h.HousingId == selected.HousingId
            );

            var room = housing?.Rooms.FirstOrDefault(
                r => r.RoomId == selected.RoomId
            );

            if (housing is null || room is null)
            {
                throw new ArgumentException(
                    "One or more selected rooms are unavailable."
                );
            }

            var capacity = room.Capacity ?? 0;
            var occupiedCount = room.OccupiedCount ?? 0;

            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "A selected room has invalid capacity."
                );
            }

            if (selected.WholeRoom)
            {
                if (room.IsReservedAsWhole || occupiedCount > 0)
                {
                    throw new ArgumentException(
                        $"Room {room.RoomId} is not available for whole-room booking."
                    );
                }
            }
            else
            {
                if (room.IsReservedAsWhole || room.AvailableSpots <= 0)
                {
                    throw new ArgumentException(
                        $"Room {room.RoomId} is not available for shared booking."
                    );
                }
            }

            var amenities = housing.HousingAmenities
                .Where(x => x.Amenity != null)
                .Select(x => x.Amenity.Name)
                .Distinct()
                .ToList();

            var cover = housing.Images
                .FirstOrDefault(x => x.IsCover)?.ImageUrl
                ?? housing.Images
                    .OrderBy(x => x.DisplayOrder)
                    .FirstOrDefault()?.ImageUrl;

            items.Add(new HousingComparisonItemDto(
     housing.HousingId,
     room.RoomId,
     selected.WholeRoom,
     housing.Title,
     housing.City?.Name,
     housing.University?.Name,
     housing.HousingType?.Name,
     room.MonthlyPrice,
     selected.WholeRoom
         ? room.MonthlyPrice
         : Math.Round(room.MonthlyPrice / capacity, 2),
     capacity,
     room.AvailableSpots,
     housing.WalkingMinutesToUniversity,
     housing.IsFurnished,
     housing.IncludesInternet,
     housing.IncludesWater,
     housing.IncludesHeating,
     housing.IncludesBills,
     housing.IsVerified,
     cover,
     amenities,
     new List<string>(),
     new List<string>()
 ));
        }
        var comparisons = BuildComparisons(
 items,
 request.Preferences
);
        items = AddProsAndCons(
    items,
    comparisons,
    request.Preferences
);

        var recommendation = GetRecommendation(comparisons);

        var summary = recommendation is null
            ? "في اختلافات بين السكنات، وكل سكن بتميز عن الثاني ببعض الخصائص. راجع تفاصيل المقارنة لتختار الأنسب."
            : $"السكن رقم {recommendation.HousingId} هو الأفضل وفق المعايير المتاحة للمقارنة.";

        return new HousingComparisonDto(
            summary,
            recommendation?.HousingId,
            recommendation?.RoomId,
            recommendation is null
                ? null
                : "هذا السكن تفوق في جميع المعايير التي ظهر فيها فائز واضح.",
            comparisons,
            items
        );
    }



    private static List<ComparisonCriterionDto> BuildComparisons(
        List<HousingComparisonItemDto> items,
        HousingComparisonPreferencesDto? preferences)
    {
        var comparisons = new List<ComparisonCriterionDto>();

        // Price: lower is better.
        AddLowerComparison(
            comparisons,
            items,
            "price",
            "السعر الشهري للطالب",
            x => x.PricePerStudent > 0
                ? x.PricePerStudent
                : null
        );

        // Walking distance: lower is better.
        AddLowerComparison(
            comparisons,
            items,
            "distance",
            "القرب من الجامعة",
            x => x.WalkingMinutes is >= 0
                ? x.WalkingMinutes.Value
                : null
        );

        // Services: available is better.
        AddBooleanComparison(
            comparisons, items,
            "internet", "الإنترنت",
            x => x.IncludesInternet, true
        );

        AddBooleanComparison(
            comparisons, items,
            "water", "الماء",
            x => x.IncludesWater, true
        );

        AddBooleanComparison(
            comparisons, items,
            "heating", "التدفئة",
            x => x.IncludesHeating, true
        );

        AddBooleanComparison(
            comparisons, items,
            "bills", "الفواتير",
            x => x.IncludesBills, true
        );

        // Verification.
        AddBooleanComparison(
            comparisons, items,
            "verified", "توثيق السكن",
            x => x.IsVerified, true
        );

        // Furnished: depends on student's preference.
        if (preferences?.Furnished is bool wantsFurnished)
        {
            AddBooleanComparison(
                comparisons, items,
                "furnished", "الأثاث",
                x => x.IsFurnished,
                wantsFurnished
            );
        }
        else
        {
            comparisons.Add(new ComparisonCriterionDto(
                "furnished",
                "الأثاث",
                "notApplicable",
                null,
                null,
                "لم تحدد تفضيلك بخصوص الأثاث، لذلك نعرض حالته دون اعتباره ميزة أو عيبًا."
            ));
        }

        return comparisons;
    }

    private static void AddLowerComparison(
        List<ComparisonCriterionDto> comparisons,
        List<HousingComparisonItemDto> items,
        string key,
        string label,
        Func<HousingComparisonItemDto, decimal?> selector)
    {
        var values = items
            .Select(x => new
            {
                Item = x,
                Value = selector(x)
            })
            .Where(x => x.Value.HasValue)
            .ToList();

        if (values.Count < 2)
        {
            comparisons.Add(new ComparisonCriterionDto(
                key, label, "unknown", null, null,
                "البيانات غير كافية للمقارنة."
            ));
            return;
        }

        var bestValue = values.Min(x => x.Value!.Value);

        var winners = values
            .Where(x => x.Value == bestValue)
            .ToList();

        if (winners.Count != 1)
        {
            comparisons.Add(new ComparisonCriterionDto(
                key, label, "tie", null, null,
                $"أقل قيمة متساوية بين {winners.Count} خيارات، وهي {bestValue}."
            ));
            return;
        }

        var winner = winners[0].Item;

        comparisons.Add(new ComparisonCriterionDto(
            key,
            label,
            "winner",
            winner.HousingId,
            winner.RoomId,
            $"الخيار الأفضل هو السكن {winner.HousingId}، بقيمة {bestValue}."
        ));
    }

    private static void AddBooleanComparison(
        List<ComparisonCriterionDto> comparisons,
        List<HousingComparisonItemDto> items,
        string key,
        string label,
        Func<HousingComparisonItemDto, bool> selector,
        bool preferredValue)
    {
        var preferredItems = items
            .Where(x => selector(x) == preferredValue)
            .ToList();

        var otherItems = items
            .Where(x => selector(x) != preferredValue)
            .ToList();

        if (preferredItems.Count == 0 ||
            otherItems.Count == 0)
        {
            comparisons.Add(new ComparisonCriterionDto(
                key,
                label,
                "tie",
                null,
                null,
                preferredItems.Count == items.Count
                    ? "جميع الخيارات متساوية في هذا المعيار."
                    : "جميع الخيارات متساوية في هذا المعيار، ولا تتوفر الميزة المطلوبة."
            ));
            return;
        }

        if (preferredItems.Count > 1)
        {
            comparisons.Add(new ComparisonCriterionDto(
                key,
                label,
                "tie",
                null,
                null,
                $"الميزة متوفرة في {preferredItems.Count} خيارات."
            ));
            return;
        }

        var winner = preferredItems[0];

        comparisons.Add(new ComparisonCriterionDto(
            key,
            label,
            "winner",
            winner.HousingId,
            winner.RoomId,
            $"الميزة متوفرة في السكن {winner.HousingId} فقط."
        ));
    }

    private static HousingComparisonRecommendation? GetRecommendation(
        List<ComparisonCriterionDto> comparisons)
    {
        var winners = comparisons
            .Where(x => x.Status == "winner")
            .ToList();

        // We need at least two independent criteria.
        if (winners.Count < 2)
            return null;

        var first = winners[0];

        // All clear winners must be the same room.
        if (winners.Any(x =>
            x.WinnerHousingId != first.WinnerHousingId ||
            x.WinnerRoomId != first.WinnerRoomId))
        {
            return null;
        }

        return new HousingComparisonRecommendation(
            first.WinnerHousingId!.Value,
            first.WinnerRoomId!.Value
        );
    }

    private record HousingComparisonRecommendation(
        int HousingId,
        int RoomId
    );

    private static List<HousingComparisonItemDto> AddProsAndCons(
        List<HousingComparisonItemDto> items,
        List<ComparisonCriterionDto> comparisons,
        HousingComparisonPreferencesDto? preferences)
    {
        return items.Select(item =>
        {
            var pros = new List<string>();
            var cons = new List<string>();

            foreach (var comparison in comparisons)
            {
                if (comparison.Status == "winner" &&
                    comparison.WinnerHousingId == item.HousingId &&
                    comparison.WinnerRoomId == item.RoomId)
                {
                    pros.Add($"يتفوق في {comparison.Label}: {comparison.Description}");
                }
                else if (comparison.Status == "winner" &&
                         comparison.WinnerHousingId != item.HousingId)
                {
                    cons.Add($"خيار آخر يتفوق في {comparison.Label}.");
                }
            }

            // Show useful factual differences when no preference was specified.
            if (preferences?.Furnished is null)
            {
                pros.Add(item.IsFurnished
                    ? "الغرفة مفروشة."
                    : "الغرفة غير مفروشة.");

                // This is factual information, not a disadvantage.
            }

            if (pros.Count == 0)
                pros.Add("لا توجد ميزة نسبية مؤكدة حسب البيانات المتاحة.");

            if (cons.Count == 0)
                cons.Add("لا توجد نقطة ضعف نسبية مؤكدة حسب البيانات المتاحة.");

            return item with
            {
                Pros = pros,
                Cons = cons
            };
        }).ToList();
    }

    private static List<string> GetMissingInformation(
        HousingCriteriaDto criteria,
        List<UniversityOptionDto> universities)
    {
        var missing = new List<string>();

        if (criteria.UniversityId is null)
        {
            missing.Add("بأي جامعة بدك يكون السكن؟");
        }
        else if (!universities.Any(
            u => u.UniversityId == criteria.UniversityId))
        {
            missing.Add("ما لقيت الجامعة المحددة، ممكن تحدد اسم الجامعة؟");
        }

        if (criteria.Gender is not ("male" or "female"))
            missing.Add("السكن لطلاب ولا لطالبات؟");

        if (criteria.MaxPrice is null or <= 0)
            missing.Add("قديش أعلى مبلغ مستعد تدفعه بالشهر؟");

        if (criteria.WholeRoom is null)
            missing.Add("بدك الغرفة كاملة ولا مشتركة؟");

        if (criteria.MaxWalkingMinutes is < 0)
            criteria.MaxWalkingMinutes = null;

        return missing;
    }

    private static void ValidateMessages(ChatRequest request)
    {
        if (request.Messages is null ||
            request.Messages.Count == 0)
        {
            throw new ArgumentException(
                "Conversation messages are required."
            );
        }

        if (request.Messages.Count > 30)
            throw new ArgumentException(
                "Maximum 30 messages are allowed."
            );

        foreach (var message in request.Messages)
        {
            if (message is null ||
                string.IsNullOrWhiteSpace(message.Text) ||
                message.Text.Length > 3000)
            {
                throw new ArgumentException(
                    "Each message must contain text up to 3000 characters."
                );
            }

            if (message.Role is not ("user" or "model"))
                throw new ArgumentException(
                    "Invalid message role."
                );
        }

        if (request.Messages[^1].Role != "user")
            throw new ArgumentException(
                "The last message must be from the user."
            );
    }
}