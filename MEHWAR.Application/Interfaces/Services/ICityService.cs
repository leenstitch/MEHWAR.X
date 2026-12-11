using MEHWAR.Application.DTOs.City;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Services
{
    public interface ICityService
    {
        Task<List<CityDto>> GetAllAsync();
    }
}
