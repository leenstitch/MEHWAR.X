using YourProject.DTOs.Admin;
using YourProject.Entities;
using YourProject.Repositories.Interfaces;
using YourProject.Services.Interfaces;

namespace YourProject.Services;

public class AdminListingService : IAdminListingService
{
    private readonly IAdminListingRepository _repository;

    public AdminListingService(IAdminListingRepository repository)
    {
        _repository = repository;
    }

    public async Task<AdminHousingStateDto?> SetFeaturedHousingAsync(int id, bool isFeatured)
    {
        var listing = await _repository.GetHousingAsync(id);
        if (listing == null)
            return null;

        listing.IsFeatured = isFeatured;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    public async Task<AdminHousingStateDto?> SetHiddenHousingAsync(int id, bool isHidden)
    {
        var listing = await _repository.GetHousingAsync(id);
        if (listing == null)
            return null;

        listing.IsHiddenByAdmin = isHidden;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    public async Task<AdminListingStateDto?> SetFeaturedSharedHousingAsync(int id, bool isFeatured)
    {
        var listing = await _repository.GetSharedHousingAsync(id);
        if (listing == null)
            return null;

        listing.IsFeatured = isFeatured;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    public async Task<AdminListingStateDto?> SetHiddenSharedHousingAsync(int id, bool isHidden)
    {
        var listing = await _repository.GetSharedHousingAsync(id);
        if (listing == null)
            return null;

        listing.IsHiddenByAdmin = isHidden;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    public async Task<AdminListingStateDto?> SetFeaturedServiceAsync(int id, bool isFeatured)
    {
        var listing = await _repository.GetServiceAsync(id);
        if (listing == null)
            return null;

        listing.IsFeatured = isFeatured;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    public async Task<AdminListingStateDto?> SetHiddenServiceAsync(int id, bool isHidden)
    {
        var listing = await _repository.GetServiceAsync(id);
        if (listing == null)
            return null;

        listing.IsHiddenByAdmin = isHidden;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    public async Task<(VerifyStatus Status, AdminHousingStateDto? Data)> VerifyHousingAsync(int id)
    {
        var listing = await _repository.GetHousingAsync(id);
        if (listing == null)
            return (VerifyStatus.NotFound, null);

        if (listing.IsHiddenByAdmin)
            return (VerifyStatus.HiddenByAdmin, null);

        if (listing.Status != ListingStatus.Active)
            return (VerifyStatus.HiddenByOwner, null);

        // نحافظ على تاريخ التوثيق الأول
        if (listing.IsVerified)
            return (VerifyStatus.AlreadyVerified, ToDto(listing));

        listing.IsVerified = true;
        listing.VerifiedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync();

        return (VerifyStatus.Verified, ToDto(listing));
    }

    public async Task<AdminHousingStateDto?> UnverifyHousingAsync(int id)
    {
        var listing = await _repository.GetHousingAsync(id);
        if (listing == null)
            return null;

        listing.IsVerified = false;
        listing.VerifiedAt = null;
        await _repository.SaveChangesAsync();

        return ToDto(listing);
    }

    private static AdminHousingStateDto ToDto(HousingListing listing)
    {
        return new AdminHousingStateDto
        {
            Id = listing.Id,
            IsFeatured = listing.IsFeatured,
            IsHiddenByAdmin = listing.IsHiddenByAdmin,
            IsVerified = listing.IsVerified,
            VerifiedAt = listing.VerifiedAt
        };
    }

    private static AdminListingStateDto ToDto(SharedHousingListing listing)
    {
        return new AdminListingStateDto
        {
            Id = listing.Id,
            IsFeatured = listing.IsFeatured,
            IsHiddenByAdmin = listing.IsHiddenByAdmin
        };
    }

    private static AdminListingStateDto ToDto(Service listing)
    {
        return new AdminListingStateDto
        {
            Id = listing.Id,
            IsFeatured = listing.IsFeatured,
            IsHiddenByAdmin = listing.IsHiddenByAdmin
        };
    }
}
