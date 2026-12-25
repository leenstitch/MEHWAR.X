using MEHWARX_SAYAAF.Data;
using MEHWARX_SAYAAF.Interfaces.Repositories;
using MEHWARX_SAYAAF.Models;
using Microsoft.EntityFrameworkCore;

namespace MEHWARX_SAYAAF.Repositories;

public class AdminHousingListingRepository : IAdminHousingListingRepository
{
    private readonly ApplicationDbContext _context;
    public AdminHousingListingRepository(ApplicationDbContext context) => _context = context;
    public Task<HousingListing?> GetByIdAsync(int id) =>
    _context.HousingListings.FirstOrDefaultAsync(x => x.HousingId == id);
    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}