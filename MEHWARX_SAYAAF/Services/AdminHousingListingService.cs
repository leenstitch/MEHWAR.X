using MEHWARX_SAYAAF.DTOs;
using MEHWARX_SAYAAF.Interfaces.Repositories;
using MEHWARX_SAYAAF.Interfaces.Services;
using MEHWARX_SAYAAF.Models.Enums;

namespace MEHWARX_SAYAAF.Services;

public class AdminHousingListingService : IAdminHousingListingService
{
    private readonly IAdminHousingListingRepository _repository;

    public AdminHousingListingService(IAdminHousingListingRepository repository) =>
        _repository = repository;

    public async Task<AdminActionResult> FeatureAsync(int id)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing is null)
            return new(404, "Housing listing not found.");

        if (listing.Status != ListingStatus.Active)
            return new(400, "Only active listings can be featured.");

        if (listing.IsHiddenByAdmin)
            return new(400, "Listings hidden by admin cannot be featured.");

        if (!listing.IsFeatured)
        {
            listing.IsFeatured = true;
            await _repository.SaveChangesAsync();
        }

        return new(200, "Listing featured successfully.", listing.IsFeatured);
    }

    public async Task<AdminActionResult> UnfeatureAsync(int id)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing is null)
            return new(404, "Housing listing not found");

        if (listing.IsFeatured)
        {
            listing.IsFeatured = false;
            await _repository.SaveChangesAsync();
        }

        return new(200, "Listing unfeatured successfully.", listing.IsFeatured);
    }
    public async Task<AdminActionResult> HideAsync(int id)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing is null)
            return new(404, "Housing listing not found");

        if (!listing.IsHiddenByAdmin)
        {
            listing.IsHiddenByAdmin = true;
            await _repository.SaveChangesAsync();
        }

        return new(200, "Listing hidden successfully.",
            HousingId: listing.HousingId,
            IsHiddenByAdmin: listing.IsHiddenByAdmin);
    }
    public async Task<AdminActionResult> UnhideAsync(int id)
    {
        var listing = await _repository.GetByIdAsync(id);

        if (listing is null)
            return new(404, "Housing listing not found");

        if (listing.IsHiddenByAdmin)
        {
            listing.IsHiddenByAdmin = false;
            await _repository.SaveChangesAsync();
        }

        return new(200, "Listing unhidden successfully.",
            HousingId: listing.HousingId,
            IsHiddenByAdmin: listing.IsHiddenByAdmin);
    }

}