using MEHWAR.Application.DTOs.City;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;

        public CityService(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public Task<List<CityDto>> GetAllAsync()
        {
            return _cityRepository.GetAllAsync();
        }
    }
}
