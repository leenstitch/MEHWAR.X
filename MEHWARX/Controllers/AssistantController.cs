using Microsoft.AspNetCore.RateLimiting;
using MEHWAR.Application.DTOs.Assistant;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MEHWARX.Controllers;

[ApiController]
[Route("api/assistant")]
[Authorize(Roles = "Student")]
[EnableRateLimiting("ai")]
public class AssistantController(
    IAssistantService assistantService
) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await assistantService.ChatAsync(
                request,
                cancellationToken
            );

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new
            {
                message = "تعذر الاتصال بمساعد الذكاء الاصطناعي حالياً."
            });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(502, new
            {
                message = "تعذر معالجة رد مساعد الذكاء الاصطناعي."
            });
        }
    }

    [HttpPost("compare")]
    public async Task<IActionResult> Compare(
        [FromBody] HousingComparisonRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await assistantService.CompareAsync(
                request,
                cancellationToken
            );

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}