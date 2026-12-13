using YourProject.DTOs.Admin;

namespace YourProject.Services.Interfaces;

public interface IAdminListingService
{
    Task<AdminHousingStateDto?> SetFeaturedHousingAsync(int id, bool isFeatured);
    Task<AdminHousingStateDto?> SetHiddenHousingAsync(int id, bool isHidden);
    Task<AdminListingStateDto?> SetFeaturedSharedHousingAsync(int id, bool isFeatured);
    Task<AdminListingStateDto?> SetHiddenSharedHousingAsync(int id, bool isHidden);
    Task<AdminListingStateDto?> SetFeaturedServiceAsync(int id, bool isFeatured);
    Task<AdminListingStateDto?> SetHiddenServiceAsync(int id, bool isHidden);

    Task<(VerifyStatus Status, AdminHousingStateDto? Data)> VerifyHousingAsync(int id);
    Task<AdminHousingStateDto?> UnverifyHousingAsync(int id);
}
