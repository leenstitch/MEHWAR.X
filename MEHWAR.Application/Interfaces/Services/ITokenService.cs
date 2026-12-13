using MEHWAR.Core.Entities.Identity;

namespace MEHWAR.Application.Interfaces.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(ApplicationUser user, string role);
    (string Token, string Hash, DateTime ExpiresAt) CreateRefreshToken();
    string Hash(string token);
}