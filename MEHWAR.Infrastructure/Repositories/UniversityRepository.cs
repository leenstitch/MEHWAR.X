using MEHWAR.Application.DTOs.Uni;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace MEHWAR.Infrastructure.Repositories
{
    public class UniversityRepository : IUniversityRepository
    {
        private readonly ApplicationDbContext _context;

        public UniversityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UniversityDto>> GetAllAsync(int? cityId)
        {
            var query = _context.Universities
                .AsNoTracking()
                .AsQueryable();

            if (cityId.HasValue)
            {
                query = query.Where(u => u.CityId == cityId.Value);
            }

            return await query
                .OrderBy(u => u.Name)
                .Select(u => new UniversityDto
                {
                    UniversityId = u.UniversityId,
                    Name = u.Name,
                    CityId = u.CityId,
                    CityName = u.City.Name
                })
                .ToListAsync();
        }
    }
}
