using MEHWAR.Application.DTOs.Home;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Repositories;
public interface IHousingSearchRepository
{
    Task<List<HousingListing>> GetCandidatesAsync(int universityId, GenderType gender);
}


