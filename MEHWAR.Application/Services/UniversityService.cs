using MEHWAR.Application.DTOs.Uni;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Services
{
    public class UniversityService : IUniversityService
    {
        private readonly IUniversityRepository _universityRepository;

        public UniversityService(IUniversityRepository universityRepository)
        {
            _universityRepository = universityRepository;
        }

        public Task<List<UniversityDto>> GetAllAsync(int? cityId)
        {
            return _universityRepository.GetAllAsync(cityId);
        }
    }
}
