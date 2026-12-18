using MEHWARX_SAYAAF.DTOs.Users;

namespace MEHWARX_SAYAAF.Interfaces.Services
{
    public interface IUserService
    {
        Task<CurrentUserDto?> GetCurrentUserAsync(int userId);
    }
}
