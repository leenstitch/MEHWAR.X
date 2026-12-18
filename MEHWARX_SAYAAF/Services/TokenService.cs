using MEHWARX_SAYAAF.Interfaces.Services;
using MEHWARX_SAYAAF.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MEHWARX_SAYAAF.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SigningCredentials _signingCredentials;

        public TokenService(IConfiguration config)
        {
            _config = config;

            var key = config["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
                throw new InvalidOperationException(
                    "Jwt:Key is missing or shorter than 32 bytes.");

            _signingCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);
        }

        public (string Token, DateTime ExpiresAt) CreateAccessToken(ApplicationUser user, string role)
        {
            var expires = DateTime.UtcNow.AddMinutes(
                _config.GetValue<int>("Jwt:AccessTokenMinutes", 15));

            // No email / phone here: a JWT is signed, not encrypted,
            // anyone holding the token can read its claims.
            var claims = new List<Claim>
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("name", user.FullName),
            new Claim("role", role),
            new Claim("token_version", user.TokenVersion.ToString()),
            new Claim("jti", Guid.NewGuid().ToString())
        };

            var jwt = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: _signingCredentials);

            return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
        }

        public (string Token, string Hash, DateTime ExpiresAt) CreateRefreshToken()
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var expires = DateTime.UtcNow.AddDays(
                _config.GetValue<int>("Jwt:RefreshTokenDays", 7));
            return (token, Hash(token), expires);
        }

        public string Hash(string token)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}