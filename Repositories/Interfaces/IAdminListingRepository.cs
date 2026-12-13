using YourProject.Entities;

namespace YourProject.Repositories.Interfaces;

public interface IAdminListingRepository
{
    Task<HousingListing?> GetHousingAsync(int id);
    Task<SharedHousingListing?> GetSharedHousingAsync(int id);
    Task<Service?> GetServiceAsync(int id);
    Task SaveChangesAsync();
}
