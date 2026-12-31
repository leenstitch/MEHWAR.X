using System.Text.Json.Serialization;

namespace MEHWARX_SAYAAF.DTOs;

public record AdminActionResult(
    int StatusCode,
    string Message,
    bool? IsFeatured = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? HousingId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? IsHiddenByAdmin = null);