using MEHWAR.Application.Common;
using MEHWAR.Application.DTOs.Auth;
using MEHWAR.Application.Exceptions;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Entities.Identity;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.Services;

public class AuthService : IAuthService
{
    // A revoked refresh token used again after this window is treated as theft.
    // The window tolerates two browser tabs refreshing at the same moment.
    private static readonly TimeSpan ReuseGracePeriod = TimeSpan.FromSeconds(10);

    private static string? _dummyHash;

    private readonly UserManager<ApplicationUser> _users;
    private readonly IAuthRepository _repo;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> users,
        IAuthRepository repo,
        ITokenService tokens,
        ILogger<AuthService> logger)
    {
        _users = users;
        _repo = repo;
        _tokens = tokens;
        _logger = logger;
    }

    public async Task<AuthResult> RegisterStudentAsync(RegisterStudentRequest r)
    {
        var email = string.IsNullOrWhiteSpace(r.UniversityEmail)
            ? null
            : r.UniversityEmail.Trim().ToLowerInvariant();

        var phone = string.IsNullOrWhiteSpace(r.PhoneNumber)
            ? null
            : NormalizePhone(r.PhoneNumber);

        if (email is null && phone is null)
            throw new AuthException("أدخل الإيميل الجامعي أو رقم الهاتف");

        if (email is not null &&
            !new EmailAddressAttribute().IsValid(email))
            throw new AuthException("صيغة الإيميل غير صحيحة");

        if (email is not null &&
            await _users.FindByEmailAsync(email) is not null)
            throw new AuthException("الإيميل مستخدم مسبقاً", 409);

        if (!await _repo.UniversityExistsAsync(r.UniversityId))
            throw new AuthException("الجامعة غير موجودة");

        var user = NewUser(r.FullName, phone, email);

        user.StudentProfile = new StudentProfile
        {
            UniversityId = r.UniversityId,
            UniversityEmail = email
        };

        return await CreateAsync(user, r.Password, "Student");
    }

    public async Task<AuthResult> RegisterOwnerAsync(RegisterOwnerRequest r)
    {
        if (!await _repo.CityExistsAsync(r.CityId))
            throw new AuthException("المدينة غير موجودة");

        var user = NewUser(
            r.FullName,
            NormalizePhone(r.PhoneNumber),
            null);

        user.HousingOwnerProfile = new HousingOwnerProfile
        {
            CityId = r.CityId
        };

        return await CreateAsync(user, r.Password, "HousingOwner");
    }

    public async Task<AuthResult> RegisterProviderAsync(RegisterProviderRequest r)
    {
        if (!await _repo.CityExistsAsync(r.CityId))
            throw new AuthException("المدينة غير موجودة");

        if (!await _repo.ServiceCategoryExistsAsync(r.ServiceCategoryId))
            throw new AuthException("نوع المحل غير موجود");

        var user = NewUser(
            r.BusinessName,
            NormalizePhone(r.PhoneNumber),
            null);

        user.ProviderProfile = new ProviderProfile
        {
            CityId = r.CityId,
            ServiceCategoryId = r.ServiceCategoryId
        };

        return await CreateAsync(user, r.Password, "Provider");
    }

    public async Task<AuthResult> LoginAsync(LoginRequest r)
    {
        var id = r.Identifier.Trim();

        var invalid = new AuthException(
            "بيانات الدخول غير صحيحة",
            401);

        ApplicationUser? user = null;

        if (id.Contains('@'))
            user = await _users.FindByEmailAsync(id);
        else if (TryNormalizePhone(id, out var phone))
            user = await _repo.GetByPhoneAsync(phone);

        if (user is null ||
            !user.IsActive ||
            await _users.IsLockedOutAsync(user))
        {
            // Spend the same time as a real password check so response
            // time does not reveal whether the account exists.
            BurnPasswordHashTime(r.Password);

            _logger.LogWarning(
                "Login rejected (unknown, inactive or locked) for {Identifier}",
                LogMasker.MaskIdentifier(id));

            throw invalid;
        }

        if (!await _users.CheckPasswordAsync(user, r.Password))
        {
            await _users.AccessFailedAsync(user);

            _logger.LogWarning(
                "Login failed (wrong password) for {Identifier}",
                LogMasker.MaskIdentifier(id));

            throw invalid;
        }

        await _users.ResetAccessFailedCountAsync(user);

        var role = (await _users.GetRolesAsync(user)).FirstOrDefault()
            ?? throw new AuthException("الحساب غير مفعّل بشكل صحيح", 403);

        return await IssueTokensAsync(user, role);
    }

    public async Task<AuthResult> RefreshAsync(string refreshToken)
    {
        var stored = await _repo.GetRefreshTokenAsync(
            _tokens.Hash(refreshToken));

        var invalid = new AuthException(
            "انتهت الجلسة، سجّل الدخول من جديد",
            401);

        if (stored is null)
            throw invalid;

        if (stored.RevokedAt is not null)
        {
            // A token that was already used/revoked is being presented again.
            // Outside the grace window this means it was probably stolen:
            // kill every session of this user.
            if (stored.RevokedAt < DateTime.UtcNow - ReuseGracePeriod)
            {
                _logger.LogWarning(
                    "Refresh token reuse detected for user {UserId}; all sessions revoked",
                    stored.UserId);

                await _repo.InTransactionAsync(async () =>
                {
                    await _repo.RevokeAllSessionsAsync(stored.UserId);
                    return true;
                });
            }

            throw invalid;
        }

        if (stored.ExpiresAt <= DateTime.UtcNow ||
            !stored.User.IsActive)
        {
            throw invalid;
        }

        return await _repo.InTransactionAsync(async () =>
        {
            if (!await _repo.TryRevokeRefreshTokenAsync(
                stored.RefreshTokenId))
            {
                throw invalid;
            }

            var role = (await _users.GetRolesAsync(stored.User)).FirstOrDefault()
                ?? throw invalid;

            return await IssueTokensAsync(stored.User, role);
        });
    }

    public async Task LogoutCurrentAsync(string refreshToken)
    {
        var stored = await _repo.GetRefreshTokenAsync(
            _tokens.Hash(refreshToken));

        if (stored is not null && stored.RevokedAt is null)
            await _repo.TryRevokeRefreshTokenAsync(stored.RefreshTokenId);
    }

    public Task LogoutAsync(int userId)
    {
        return _repo.InTransactionAsync(async () =>
        {
            await _repo.RevokeAllSessionsAsync(userId);
            return true;
        });
    }

    // ---------------- Helpers ----------------

    private static ApplicationUser NewUser(
        string name,
        string? phone,
        string? email)
    {
        return new ApplicationUser
        {
            FullName = name.Trim(),
            PhoneNumber = phone,
            Email = email,
            UserName = email ?? phone,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    private async Task<AuthResult> CreateAsync(
        ApplicationUser user,
        string password,
        string role)
    {
        if (user.PhoneNumber is not null &&
            await _repo.PhoneExistsAsync(user.PhoneNumber))
        {
            throw new AuthException(
                "رقم الهاتف مستخدم مسبقاً",
                409);
        }

        return await _repo.InTransactionAsync(async () =>
        {
            Ensure(await _users.CreateAsync(user, password));

            Ensure(await _users.AddToRoleAsync(user, role));

            return await IssueTokensAsync(user, role);
        });
    }

    private async Task<AuthResult> IssueTokensAsync(
        ApplicationUser user,
        string role)
    {
        var access = _tokens.CreateAccessToken(user, role);

        var refresh = _tokens.CreateRefreshToken();

        await _repo.AddRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refresh.Hash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = refresh.ExpiresAt
        });

        await _repo.SaveChangesAsync();

        return new AuthResult
        {
            Response = new AuthResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Role = role,
                AccessToken = access.Token,
                AccessTokenExpiresAt = access.ExpiresAt
            },

            RefreshToken = refresh.Token,

            RefreshTokenExpiresAt = refresh.ExpiresAt
        };
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new AuthException(
                string.Join(
                    " | ",
                    result.Errors.Select(e => e.Description)));
        }
    }

    // Uses the configured hasher (same iteration count as real passwords)
    private void BurnPasswordHashTime(string password)
    {
        _dummyHash ??= _users.PasswordHasher.HashPassword(
            new ApplicationUser(),
            Guid.NewGuid().ToString("N"));

        _users.PasswordHasher.VerifyHashedPassword(
            new ApplicationUser(),
            _dummyHash,
            password);
    }

    // +970599..., 00972599..., 0599-... => 0599...
    private static bool TryNormalizePhone(string input, out string phone)
    {
        var digits = string.Concat(
            input.Where(char.IsDigit)
                .Select(c => (int)char.GetNumericValue(c)));

        if (digits.StartsWith("00"))
            digits = digits[2..];

        if (digits.StartsWith("970") ||
            digits.StartsWith("972"))
        {
            digits = "0" + digits[3..].TrimStart('0');
        }

        phone = digits;

        return digits.Length is >= 9 and <= 15;
    }

    private static string NormalizePhone(string input)
        => TryNormalizePhone(input, out var phone)
            ? phone
            : throw new AuthException("رقم الهاتف غير صحيح");
}