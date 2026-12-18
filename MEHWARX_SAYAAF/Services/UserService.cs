using MEHWARX_SAYAAF.DTOs.Users;
using MEHWARX_SAYAAF.Interfaces.Repositories;
using MEHWARX_SAYAAF.Interfaces.Services;

namespace MEHWARX_SAYAAF.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Task<CurrentUserDto?> GetCurrentUserAsync(int userId)
        {
            return _userRepository.GetCurrentUserAsync(userId);
        }
    }
}