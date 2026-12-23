using MEHWAR.Application.DTOs.Home;
using MEHWAR.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using MEHWAR.Application.Interfaces.Services;
namespace MEHWARX.Controllers;
[ApiController]
[Route("api/v1/housing")]
public class HousingSearchController(IHousingSearchService service) : ControllerBase
{
    [HttpPost("search")]
    public async Task<IActionResult> Search(HousingSearchDto dto) =>
        Ok(await service.SearchAsync(dto));
}
