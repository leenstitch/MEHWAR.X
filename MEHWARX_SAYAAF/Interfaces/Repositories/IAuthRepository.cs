
using MEHWARX_SAYAAF.Models;

namespace MEHWARX_SAYAAF.Interfaces.Repositories;

public interface IAuthRepository
{
    Task<bool> PhoneExistsAsync(string phone);
    Task<bool> UniversityExistsAsync(int universityId);
    Task<bool> CityExistsAsync(int cityId);
    Task<bool> ServiceCategoryExistsAsync(int categoryId);
    Task<ApplicationUser?> GetByPhoneAsync(string phone);
    Task<bool> IsTokenVersionValidAsync(int userId, int tokenVersion);

    Task AddRefreshTokenAsync(RefreshToken token);
    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);
    Task<bool> TryRevokeRefreshTokenAsync(long refreshTokenId);
    Task RevokeAllSessionsAsync(int userId);

    Task SaveChangesAsync();
    Task<T> InTransactionAsync<T>(Func<Task<T>> action);
}