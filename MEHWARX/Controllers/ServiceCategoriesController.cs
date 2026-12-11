
using MEHWAR.Application.DTOs.Service;
using MEHWAR.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MEHWARX.Controllers.Lookups;

[ApiController]
[Route("api/v1/service-categories")]
public class ServiceCategoriesController : ControllerBase
{
    private readonly IServiceCategoryService _serviceCategoryService;

    public ServiceCategoriesController(IServiceCategoryService serviceCategoryService)
    {
        _serviceCategoryService = serviceCategoryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServiceCategoryDto>>> GetAll()
    {
        var categories = await _serviceCategoryService.GetAllAsync();

        return Ok(categories);
    }
}
