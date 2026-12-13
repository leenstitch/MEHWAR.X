using MEHWAR.Application.DTOs.Users;

namespace MEHWAR.Application.Interfaces.Services;

public interface IUserService
{
    Task<CurrentUserDto?> GetCurrentUserAsync(Guid userId);
}
