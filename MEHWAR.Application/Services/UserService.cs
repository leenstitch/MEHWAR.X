using MEHWAR.Application.DTOs.Users;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Application.Interfaces.Services;

namespace MEHWAR.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<CurrentUserDto?> GetCurrentUserAsync(Guid userId)
    {
        return _userRepository.GetCurrentUserAsync(userId);
    }
}
