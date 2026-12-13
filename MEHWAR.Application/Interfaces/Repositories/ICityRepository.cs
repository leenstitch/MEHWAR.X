using MEHWAR.Application.DTOs.City;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Repositories
{
    public interface ICityRepository
    {
        Task<List<CityDto>> GetAllAsync();
    }
}
