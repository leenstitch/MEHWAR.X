using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;

namespace MEHWAR.Application.Services;

public class AssistantService(
    IGeminiService gemini,
    IAssistantRepository assistantRepository,
    IHousingSearchService housingSearch
) : IAssistantService
{
    public async Task<ChatResponse> ChatAsync(
        ChatRequest request, CancellationToken cancellationToken = default)
    {
        ValidateMessages(request);

        var universities = await assistantRepository.GetUniversitiesAsync(cancellationToken);
        var amenities = await assistantRepository.GetAmenitiesAsync(cancellationToken);

        var c = await gemini.ExtractCriteriaAsync(
            request.Messages, universities, amenities, cancellationToken);

        if (c.PlacesCount == 1) c.RoomsCount = 1;
        if (c.MaxPrice is null && c.PlacesCount > 0)
            c.MaxPrice = c.MaxTotalPrice / c.PlacesCount;
        if (c.MaxWalkingMinutes < 0) c.MaxWalkingMinutes = null;
        c.AmenityIds = c.AmenityIds?
            .Where(id => amenities.Any(a => a.AmenityId == id))
            .Distinct().ToList();

        var missing = GetMissingInformation(c, universities);
        if (missing.Count > 0)
            return new ChatResponse(string.Join("\n", missing), true, c, null);

        var results = await housingSearch.SearchAsync(new HousingSearchDto(
            c.UniversityId!.Value,
            c.Gender == "female" ? GenderType.Female : GenderType.Male,
            c.MaxPrice!.Value,
            c.WholeRoom!.Value,
            c.MaxWalkingMinutes,
            c.Furnished,
            c.Internet,
            c.Water,
            c.Heating,
            c.Bills,
            c.PlacesCount!.Value,
            c.RoomsCount == 0 ? null : c.RoomsCount,
            c.AmenityIds));
        await assistantRepository.SaveSearchLogAsync(new HousingSearchLog
        {
            ConversationId = request.ConversationId ?? Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UniversityId = c.UniversityId!.Value,
            Gender = c.Gender == "female" ? GenderType.Female : GenderType.Male,
            MaxPrice = c.MaxPrice!.Value,
            WholeRoom = c.WholeRoom!.Value,
            PlacesCount = c.PlacesCount!.Value,
            RoomsCount = c.RoomsCount == 0 ? null : c.RoomsCount,
            MaxWalkingMinutes = c.MaxWalkingMinutes,
            Furnished = c.Furnished,
            Internet = c.Internet,
            Water = c.Water,
            Heating = c.Heating,
            Bills = c.Bills,
            AmenityIds = c.AmenityIds is { Count: > 0 } ids ? string.Join(",", ids) : null,
            Results = results.Select((r, i) => new HousingSearchLogResult
            {
                HousingId = r.HousingId,
                Rank = i + 1,
                MatchPercent = r.MatchPercent,
                PricePerPerson = r.PricePerPerson
            }).ToList()
        }, cancellationToken);
        var reply = results.Count > 0
            ? "لقيتلك السكنات الأقرب لمواصفاتك. رتبتها حسب نسبة التطابق."
            : "ما لقيت سكن متاح ضمن ميزانيتك ومواصفاتك حالياً.";

        return new ChatResponse(reply, false, c, results);
    }

    private static List<string> GetMissingInformation(
        HousingCriteriaDto c, List<UniversityOptionDto> universities)
    {
        var missing = new List<string>();

        if (!universities.Any(u => u.UniversityId == c.UniversityId))
            missing.Add("بأي جامعة بدك يكون السكن؟");

        if (c.Gender is not ("male" or "female"))
            missing.Add("السكن لطلاب ولا لطالبات؟");

        if (c.PlacesCount is null or < 1 or > 10)
            missing.Add("لكم شخص بدك السكن؟ (لحد 10)");
        else if (c.PlacesCount > 1 &&
                 (c.RoomsCount is null || c.RoomsCount < 0 || c.RoomsCount > c.PlacesCount))
            missing.Add("بدكم غرفة وحدة، ولا كم غرفة، ولا مش فارقة؟");

        if (c.MaxPrice is null or <= 0)
            missing.Add("قديش أعلى مبلغ للشخص الواحد بالشهر؟");

        if (c.WholeRoom is null)
            missing.Add("بدكم الغرفة لإلكم لحالكم ولا عادي يشارككم حدا؟");

        return missing;
    }

    private static void ValidateMessages(ChatRequest request)
    {
        if (request.Messages is null || request.Messages.Count is 0 or > 30)
            throw new ArgumentException("المحادثة لازم تكون من 1 لـ30 رسالة.");

        if (request.Messages.Any(m => m is null || string.IsNullOrWhiteSpace(m.Text)
                || m.Text.Length > 3000 || m.Role is not ("user" or "model")))
            throw new ArgumentException("في رسالة غير صالحة.");

        if (request.Messages[^1].Role != "user")
            throw new ArgumentException("آخر رسالة لازم تكون من المستخدم.");
    }
}