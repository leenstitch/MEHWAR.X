using MEHWAR.Application.DTOs.Uni;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Services
{
    public interface IUniversityService
    {
        Task<List<UniversityDto>> GetAllAsync(int? cityId);
    }
}
