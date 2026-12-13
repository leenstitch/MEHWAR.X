using MEHWAR.Application.DTOs.Uni;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Repositories
{
    public interface IUniversityRepository
    {
        Task<List<UniversityDto>> GetAllAsync(int? cityId);
    }
}
