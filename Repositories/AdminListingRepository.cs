using YourProject.Data;
using YourProject.Entities;
using YourProject.Repositories.Interfaces;

namespace YourProject.Repositories;

public class AdminListingRepository : IAdminListingRepository
{
    private readonly AppDbContext _context;

    public AdminListingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<HousingListing?> GetHousingAsync(int id)
    {
        return await _context.HousingListings.FindAsync(id);
    }

    public async Task<SharedHousingListing?> GetSharedHousingAsync(int id)
    {
        return await _context.SharedHousingListings.FindAsync(id);
    }

    public async Task<Service?> GetServiceAsync(int id)
    {
        return await _context.Services.FindAsync(id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
