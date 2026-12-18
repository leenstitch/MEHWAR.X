using MEHWARX_SAYAAF.Data;
using MEHWARX_SAYAAF.DTOs.Users;
using MEHWARX_SAYAAF.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MEHWARX_SAYAAF.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CurrentUserDto?> GetCurrentUserAsync(int userId)
        {
            return await _context.Users
                .AsNoTracking()
               .Where(u => u.Id == userId)
                .Select(u => new CurrentUserDto
                {
                    UserId = u.Id,
                    FullName = u.FullName,
                    Email = u.Email!,
                    PhoneNumber = u.PhoneNumber,
                    Role = (from userRole in _context.UserRoles
                            join role in _context.Roles on userRole.RoleId equals role.Id
                            where userRole.UserId == u.Id
                            select role.Name).FirstOrDefault()!
                })
                .FirstOrDefaultAsync();
        }
    }
}