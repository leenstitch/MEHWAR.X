using MEHWARX_SAYAAF.DTOs.Users;

namespace MEHWARX_SAYAAF.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<CurrentUserDto?> GetCurrentUserAsync(int userId);
    }
}
