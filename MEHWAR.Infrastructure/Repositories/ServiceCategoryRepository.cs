using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MEHWAR.Application.DTOs.Service;
namespace MEHWAR.Infrastructure.Repositories
{
    public class ServiceCategoryRepository : IServiceCategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServiceCategoryDto>> GetAllAsync()
        {
            return await _context.ServiceCategories
                .AsNoTracking()
                .OrderBy(sc => sc.Name)
                .Select(sc => new ServiceCategoryDto
                {
                    ServiceCategoryId = sc.ServiceCategoryId,
                    Name = sc.Name
                })
                .ToListAsync();
        }
    }
}
