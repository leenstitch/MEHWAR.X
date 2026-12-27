using MEHWAR.Application.DTOs.Home;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Services
{
    public interface IHousingService
    {
        Task<List<FeaturedHousingDto>> GetFeaturedAsync(int take, bool showPhone, CancellationToken ct);
    }
}
