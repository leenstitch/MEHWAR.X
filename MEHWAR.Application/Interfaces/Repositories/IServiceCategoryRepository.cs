using MEHWAR.Application.DTOs.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Repositories
{
    public interface IServiceCategoryRepository
    {
        Task<List<ServiceCategoryDto>> GetAllAsync();
    }
}
