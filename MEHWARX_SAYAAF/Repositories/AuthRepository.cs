using MEHWARX_SAYAAF.Interfaces.Repositories;
using MEHWARX_SAYAAF.Data;
using MEHWARX_SAYAAF.Models;
using Microsoft.EntityFrameworkCore;
namespace MEHWARX_SAYAAF.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _db;

        public AuthRepository(ApplicationDbContext db) => _db = db;

        public Task<bool> PhoneExistsAsync(string phone)
            => _db.Users.AnyAsync(u => u.PhoneNumber == phone);

        public Task<bool> UniversityExistsAsync(int universityId)
            => _db.Universities.AnyAsync(u => u.UniversityId == universityId);

        public Task<bool> CityExistsAsync(int cityId)
            => _db.Cities.AnyAsync(c => c.CityId == cityId);

        public Task<bool> ServiceCategoryExistsAsync(int categoryId)
            => _db.ServiceCategories.AnyAsync(c => c.ServiceCategoryId == categoryId);

        public Task<ApplicationUser?> GetByPhoneAsync(string phone)
            => _db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phone);

        public Task<bool> IsTokenVersionValidAsync(int userId, int tokenVersion)
            => _db.Users.AnyAsync(u =>
                u.Id == userId && u.IsActive && u.TokenVersion == tokenVersion);

        public async Task AddRefreshTokenAsync(RefreshToken token)
            => await _db.RefreshTokens.AddAsync(token);

        public Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
            => _db.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        // Atomic: two concurrent requests cannot both use the same token
        public async Task<bool> TryRevokeRefreshTokenAsync(long refreshTokenId)
            => await _db.RefreshTokens
                .Where(t => t.RefreshTokenId == refreshTokenId && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, DateTime.UtcNow)) == 1;

        public async Task RevokeAllSessionsAsync(int userId)
        {
            await _db.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, DateTime.UtcNow));

            // Invalidates every access token issued before now
            await _db.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.TokenVersion, u => u.TokenVersion + 1));
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();

        public async Task<T> InTransactionAsync<T>(Func<Task<T>> action)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            var result = await action();
            await transaction.CommitAsync();
            return result;
        }
    }
}