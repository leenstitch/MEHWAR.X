using MEHWARX_SAYAAF.Models;

namespace MEHWARX_SAYAAF.Interfaces.Services
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateAccessToken(ApplicationUser user, string role);
        (string Token, string Hash, DateTime ExpiresAt) CreateRefreshToken();
        string Hash(string token);
    }
}
