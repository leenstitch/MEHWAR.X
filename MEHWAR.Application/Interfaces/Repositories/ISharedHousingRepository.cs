using MEHWAR.Application.DTOs.SharedHousing;

using MEHWAR.Core.Entities;
using MEHWAR.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Repositories
{
    public interface ISharedHousingRepository
    {
        Task<(List<SharedHousingListing> Items, int Total)> SearchAsync(
            SharedHousingQuery query, bool publicOnly, int? ownerId, CancellationToken ct);
        Task<SharedHousingListing?> GetAsync(int id, CancellationToken ct);
        Task<SharedHousingListing?> GetDraftAsync(int userId, CancellationToken ct);
        Task<bool> IsStudentAsync(int userId, CancellationToken ct);
        Task<bool> CityExistsAsync(int cityId, CancellationToken ct);
        Task<bool> UniversityExistsAsync(int universityId, int? cityId, CancellationToken ct);
        void Add(SharedHousingListing listing);
        Task SaveAsync(CancellationToken ct);
}


}
