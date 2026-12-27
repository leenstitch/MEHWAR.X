using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace MEHWAR.Infrastructure.Services;

public class GeminiService(
    HttpClient httpClient,
    IConfiguration configuration
) : IGeminiService
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public async Task<HousingCriteriaDto> ExtractCriteriaAsync(
        List<ChatMessageDto> messages,
        List<UniversityOptionDto> universities,
        List<AmenityOptionDto> amenities,
        CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["Gemini:ApiKey"];
        var model = configuration["Gemini:Model"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException(
                "Gemini API key is not configured.");

        if (string.IsNullOrWhiteSpace(model))
            throw new InvalidOperationException(
                "Gemini model is not configured.");

        var prompt = $$"""
        أنت مساعد سكن طلابي لمنصة MEHWAR.X.

        مهمتك استخراج تفضيلات السكن من المحادثة كاملة.

        أرجع JSON فقط، بدون Markdown وبدون أي شرح خارجه.

        استخدم الحقول التالية بالضبط:
        {"universityId":null,"gender":null,"maxPrice":null,"maxTotalPrice":null,
        "wholeRoom":null,"placesCount":null,"roomsCount":null,"maxWalkingMinutes":null,
        "furnished":null,"internet":null,"water":null,"heating":null,"bills":null,
        "amenityIds":[]}

        القواعد:

        1. لا تخمن أي معلومة لم يذكرها المستخدم.
        2. المعلومة غير المذكورة تكون null.
        3. gender إما male أو female. "أنا طالب" أو "شب" تعني male، و"أنا طالبة" أو "صبية" تعني female.
        7. إذا ذكر المستخدم اسم جامعة، اختر UniversityId المطابق من القائمة فقط.
        8. إذا لم تجد الجامعة في القائمة، ضع universityId = null.
        9. القيم المنطقية تكون true أو false أو null.
        10. لا تستخرج تفضيلات من رسائل المساعد السابقة.
        11. إذا عدّل المستخدم تفضيلاً سابقاً، اعتمد آخر معلومة صريحة ذكرها.
        12. placesCount = عدد الأشخاص أو الأسرّة المطلوبة. "أنا" أو "بدي مكان" أو "بدي سرير" تعني 1، و"مكانين" تعني 2.
        
        13. roomsCount = عدد الغرف. "بنفس الغرفة" = 1، "مش فارقة" = 0.
        14. amenityIds من القائمة التالية فقط.
        15. water و internet و heating و bills تعني "مشمول بالأجرة"، واجعلها true فقط إذا قال المستخدم إنها مشمولة أو ضمن السعر. طلب وجود الشيء في السكن يوضع في amenityIds.
        التجهيزات المتاحة:
        {{JsonSerializer.Serialize(amenities, JsonOptions)}}
        الجامعات المتاحة:
        {{JsonSerializer.Serialize(universities, JsonOptions)}}
        """;

        var contents = messages.Select(m => new
        {
            role = m.Role,
            parts = new[]
            {
                new { text = m.Text }
            }
        }).ToList();

        var body = new
        {
            systemInstruction = new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            },
            contents,
            generationConfig = new
            {
                responseMimeType = "application/json",
                temperature = 0.1
            }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1beta/models/{Uri.EscapeDataString(model)}:generateContent"
        );

        request.Headers.Add("x-goog-api-key", apiKey);
        request.Content = JsonContent.Create(body);

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini request failed with status code {(int)response.StatusCode}.",
                null,
                response.StatusCode
            );
        }

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken)
        );

        var root = document.RootElement;

        if (!root.TryGetProperty("candidates", out var candidates) ||
            candidates.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "Gemini did not return a valid candidate.");
        }

        var candidate = candidates[0];

        if (!candidate.TryGetProperty("content", out var content) ||
            !content.TryGetProperty("parts", out var parts) ||
            parts.GetArrayLength() == 0 ||
            !parts[0].TryGetProperty("text", out var textElement))
        {
            throw new InvalidOperationException(
                "Gemini response does not contain text.");
        }

        var json = textElement.GetString();

        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException(
                "Gemini returned an empty response.");

        return JsonSerializer.Deserialize<HousingCriteriaDto>(
            json,
            JsonOptions
        ) ?? throw new InvalidOperationException(
            "Could not deserialize Gemini criteria.");
    }
}