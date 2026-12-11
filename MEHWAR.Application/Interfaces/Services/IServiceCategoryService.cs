using MEHWAR.Application.DTOs.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Services
{
    public interface IServiceCategoryService
    {
        Task<List<ServiceCategoryDto>> GetAllAsync();
    }
}
