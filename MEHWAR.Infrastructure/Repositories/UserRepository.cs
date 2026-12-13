using MEHWAR.Application.DTOs.Users;
using MEHWAR.Application.Interfaces.Repositories;
using MEHWAR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MEHWAR.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CurrentUserDto?> GetCurrentUserAsync(Guid userId)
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
