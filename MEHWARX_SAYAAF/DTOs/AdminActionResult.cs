namespace MEHWARX_SAYAAF.DTOs;

public record AdminActionResult(int StatusCode, string Message, bool? IsFeatured = null);