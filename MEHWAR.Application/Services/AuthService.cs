
using MEHWAR.Application.DTOs.Auth;
using MEHWAR.Application.Exceptions;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;
using MEHWAR.Core.Entities;
using MEHWAR.Core.Entities.Identity;

using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IAuthRepository _repo;
    private readonly ITokenService _tokens;

    public AuthService(
        UserManager<ApplicationUser> users,
        IAuthRepository repo,
        ITokenService tokens)
    {
        _users = users;
        _repo = repo;
        _tokens = tokens;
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

        var user = id.Contains('@')
            ? await _users.FindByEmailAsync(id)
            : await _repo.GetByPhoneAsync(NormalizePhone(id));

        var invalid = new AuthException(
            "بيانات الدخول غير صحيحة",
            401);

        if (user is null ||
            !user.IsActive ||
            await _users.IsLockedOutAsync(user))
        {
            throw invalid;
        }

        if (!await _users.CheckPasswordAsync(user, r.Password))
        {
            await _users.AccessFailedAsync(user);
            throw invalid;
        }

        await _users.ResetAccessFailedCountAsync(user);

        var role = (await _users.GetRolesAsync(user)).First();

        return await IssueTokensAsync(user, role);
    }

    public async Task<AuthResult> RefreshAsync(string refreshToken)
    {
        var stored = await _repo.GetRefreshTokenAsync(
            _tokens.Hash(refreshToken));

        var invalid = new AuthException(
            "انتهت الجلسة، سجّل الدخول من جديد",
            401);

        if (stored is null ||
            stored.RevokedAt is not null ||
            stored.ExpiresAt <= DateTime.UtcNow ||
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

            var role = (await _users.GetRolesAsync(stored.User)).First();

            return await IssueTokensAsync(stored.User, role);
        });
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

    // +970599..., 00972599..., 0599-... => 0599...
    private static string NormalizePhone(string input)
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

        if (digits.Length is < 9 or > 15)
            throw new AuthException("رقم الهاتف غير صحيح");

        return digits;
    }
}


//using MEHWAR.Application.DTOs.Auth;
//using MEHWAR.Application.Exceptions;
//using MEHWAR.Application.Interfaces.Repositories;
//using MEHWAR.Application.Interfaces.Services;
//using MEHWAR.Core.Entities;
//using MEHWAR.Core.Entities.Identity;

//using Microsoft.AspNetCore.Identity;
//using System.ComponentModel.DataAnnotations;

//namespace MEHWAR.Application.Services;

//public class AuthService : IAuthService
//{
//    private readonly UserManager<ApplicationUser> _users;
//    private readonly IAuthRepository _repo;
//    private readonly ITokenService _tokens;

//    public AuthService(UserManager<ApplicationUser> users, IAuthRepository repo, ITokenService tokens)
//    {
//        _users = users;
//        _repo = repo;
//        _tokens = tokens;
//    }

//    public async Task<AuthResponse> RegisterStudentAsync(RegisterStudentRequest r)
//    {
//        var email = string.IsNullOrWhiteSpace(r.UniversityEmail) ? null : r.UniversityEmail.Trim().ToLowerInvariant();
//        var phone = string.IsNullOrWhiteSpace(r.PhoneNumber) ? null : NormalizePhone(r.PhoneNumber);

//        if (email is null && phone is null)
//            throw new AuthException("أدخل الإيميل الجامعي أو رقم الهاتف");
//        if (email is not null && !new EmailAddressAttribute().IsValid(email))
//            throw new AuthException("صيغة الإيميل غير صحيحة");
//        if (email is not null && await _users.FindByEmailAsync(email) is not null)
//            throw new AuthException("الإيميل مستخدم مسبقاً", 409);
//        if (!await _repo.UniversityExistsAsync(r.UniversityId))
//            throw new AuthException("الجامعة غير موجودة");

//        var user = NewUser(r.FullName, phone, email);
//        user.StudentProfile = new StudentProfile
//        {
//            UniversityId = r.UniversityId,
//            UniversityEmail = email
//        };

//        return await CreateAsync(user, r.Password, "Student");
//    }

//    public async Task<AuthResponse> RegisterOwnerAsync(RegisterOwnerRequest r)
//    {
//        if (!await _repo.CityExistsAsync(r.CityId))
//            throw new AuthException("المدينة غير موجودة");

//        var user = NewUser(r.FullName, NormalizePhone(r.PhoneNumber), null);
//        user.HousingOwnerProfile = new HousingOwnerProfile { CityId = r.CityId };

//        return await CreateAsync(user, r.Password, "HousingOwner");
//    }

//    public async Task<AuthResponse> RegisterProviderAsync(RegisterProviderRequest r)
//    {
//        if (!await _repo.CityExistsAsync(r.CityId))
//            throw new AuthException("المدينة غير موجودة");
//        if (!await _repo.ServiceCategoryExistsAsync(r.ServiceCategoryId))
//            throw new AuthException("نوع المحل غير موجود");

//        // Business name is stored in FullName
//        var user = NewUser(r.BusinessName, NormalizePhone(r.PhoneNumber), null);
//        user.ProviderProfile = new ProviderProfile
//        {
//            CityId = r.CityId,
//            ServiceCategoryId = r.ServiceCategoryId
//        };

//        return await CreateAsync(user, r.Password, "Provider");
//    }

//    public async Task<AuthResponse> LoginAsync(LoginRequest r)
//    {
//        var id = r.Identifier.Trim();
//        var user = id.Contains('@')
//            ? await _users.FindByEmailAsync(id)
//            : await _repo.GetByPhoneAsync(NormalizePhone(id));

//        var invalid = new AuthException("بيانات الدخول غير صحيحة", 401);

//        if (user is null || !user.IsActive || await _users.IsLockedOutAsync(user))
//            throw invalid;

//        if (!await _users.CheckPasswordAsync(user, r.Password))
//        {
//            await _users.AccessFailedAsync(user);
//            throw invalid;
//        }

//        await _users.ResetAccessFailedCountAsync(user);
//        var role = (await _users.GetRolesAsync(user)).First();
//        return await IssueTokensAsync(user, role);
//    }

//    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest r)
//    {
//        var stored = await _repo.GetRefreshTokenAsync(_tokens.Hash(r.RefreshToken));
//        var invalid = new AuthException("انتهت الجلسة، سجّل الدخول من جديد", 401);

//        if (stored is null || stored.RevokedAt is not null ||
//            stored.ExpiresAt <= DateTime.UtcNow || !stored.User.IsActive)
//            throw invalid;

//        return await _repo.InTransactionAsync(async () =>
//        {
//            if (!await _repo.TryRevokeRefreshTokenAsync(stored.RefreshTokenId))
//                throw invalid;

//            var role = (await _users.GetRolesAsync(stored.User)).First();
//            return await IssueTokensAsync(stored.User, role);
//        });
//    }

//    public Task LogoutAsync(int userId)
//        => _repo.InTransactionAsync(async () =>
//        {
//            await _repo.RevokeAllSessionsAsync(userId);
//            return true;
//        });

//    // ---------- Helpers ----------

//    private static ApplicationUser NewUser(string name, string? phone, string? email) => new()
//    {
//        FullName = name.Trim(),
//        PhoneNumber = phone,
//        Email = email,
//        UserName = email ?? phone,
//        CreatedAt = DateTime.UtcNow,
//        IsActive = true
//    };

//    private async Task<AuthResponse> CreateAsync(ApplicationUser user, string password, string role)
//    {
//        if (user.PhoneNumber is not null && await _repo.PhoneExistsAsync(user.PhoneNumber))
//            throw new AuthException("رقم الهاتف مستخدم مسبقاً", 409);

//        return await _repo.InTransactionAsync(async () =>
//        {
//            Ensure(await _users.CreateAsync(user, password));
//            Ensure(await _users.AddToRoleAsync(user, role));
//            return await IssueTokensAsync(user, role);
//        });
//    }

//    private async Task<AuthResponse> IssueTokensAsync(ApplicationUser user, string role)
//    {
//        var access = _tokens.CreateAccessToken(user, role);
//        var refresh = _tokens.CreateRefreshToken();

//        await _repo.AddRefreshTokenAsync(new RefreshToken
//        {
//            UserId = user.Id,
//            TokenHash = refresh.Hash,
//            CreatedAt = DateTime.UtcNow,
//            ExpiresAt = refresh.ExpiresAt
//        });
//        await _repo.SaveChangesAsync();

//        return new AuthResponse
//        {
//            UserId = user.Id,
//            FullName = user.FullName,
//            Role = role,
//            AccessToken = access.Token,
//            AccessTokenExpiresAt = access.ExpiresAt,
//            RefreshToken = refresh.Token,
//            RefreshTokenExpiresAt = refresh.ExpiresAt
//        };
//    }

//    private static void Ensure(IdentityResult result)
//    {
//        if (!result.Succeeded)
//            throw new AuthException(string.Join(" | ", result.Errors.Select(e => e.Description)));
//    }

//    // +970599..., 00972599..., 0599-... => 0599...
//    private static string NormalizePhone(string input)
//    {
//        var digits = string.Concat(input.Where(char.IsDigit).Select(c => (int)char.GetNumericValue(c)));
//        if (digits.StartsWith("00")) digits = digits[2..];
//        if (digits.StartsWith("970") || digits.StartsWith("972")) digits = "0" + digits[3..].TrimStart('0');

//        if (digits.Length is < 9 or > 15)
//            throw new AuthException("رقم الهاتف غير صحيح");
//        return digits;
//    }
//}