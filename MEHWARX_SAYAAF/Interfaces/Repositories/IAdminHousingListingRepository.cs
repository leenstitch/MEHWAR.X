using MEHWARX_SAYAAF.Models;

namespace MEHWARX_SAYAAF.Interfaces.Repositories;

public interface IAdminHousingListingRepository
{
    Task<HousingListing?> GetByIdAsync(int id);
    Task SaveChangesAsync();
}