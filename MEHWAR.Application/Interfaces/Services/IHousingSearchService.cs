using MEHWAR.Application.DTOs.Home;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Services;
public interface IHousingSearchService
{
    Task<List<HousingMatchDto>> SearchAsync(HousingSearchDto q);
}
