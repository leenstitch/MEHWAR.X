using MEHWAR.Application.DTOs.Users;

namespace MEHWAR.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<CurrentUserDto?> GetCurrentUserAsync(Guid userId);
}
