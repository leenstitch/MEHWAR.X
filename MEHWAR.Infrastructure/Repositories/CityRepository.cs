using MEHWAR.Application.DTOs.City;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace MEHWAR.Infrastructure.Repositories
{
    public class CityRepository : ICityRepository
    {
        private readonly ApplicationDbContext _context;

        public CityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CityDto>> GetAllAsync()
        {
            return await _context.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CityDto
                {
                    CityId = c.CityId,
                    Name = c.Name
                })
                .ToListAsync();
        }
    }
}
