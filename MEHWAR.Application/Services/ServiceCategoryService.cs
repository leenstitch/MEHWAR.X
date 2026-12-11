using MEHWAR.Application.DTOs.Service;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Services
{
    public class ServiceCategoryService : IServiceCategoryService
    {
        private readonly IServiceCategoryRepository _serviceCategoryRepository;

        public ServiceCategoryService(IServiceCategoryRepository serviceCategoryRepository)
        {
            _serviceCategoryRepository = serviceCategoryRepository;
        }

        public Task<List<ServiceCategoryDto>> GetAllAsync()
        {
            return _serviceCategoryRepository.GetAllAsync();
        }
    }
}
