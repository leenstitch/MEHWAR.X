using MEHWAR.Application.DTOs.Common;
using MEHWAR.Application.DTOs.SharedHousing;
using MEHWAR.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MEHWAR.Application.Interfaces.Services
{
   public interface ISharedHousingService
    {
        Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> GetPublicAsync(SharedHousingQuery q, int? userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> GetMineAsync(SharedHousingQuery q, int userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.PagedResult<SharedHousingSummary>> GetAllAsync(SharedHousingQuery q, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<SharedHousingDetails>> GetByIdAsync(int id, int? userId, bool isAdmin, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<SharedHousingDetails>> CreateAsync(SharedHousingRequest r, int userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<SharedHousingDetails>> UpdateAsync(int id, SharedHousingRequest r, int userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<SharedHousingDetails>> GetDraftAsync(int userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<SharedHousingDetails>> SaveDraftAsync(SharedHousingDraftRequest r, int userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<SharedHousingDetails>> PublishDraftAsync(int userId, CancellationToken ct);
        Task<MEHWAR.Application.DTOs.Common.ServiceResult<bool>> SetOwnerHiddenAsync(int id, bool hidden, int userId, CancellationToken ct);
       
    }
}
