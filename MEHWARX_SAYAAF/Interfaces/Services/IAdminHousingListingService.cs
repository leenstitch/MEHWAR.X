using MEHWARX_SAYAAF.DTOs;

namespace MEHWARX_SAYAAF.Interfaces.Services;

public interface IAdminHousingListingService
{
    Task<AdminActionResult> FeatureAsync(int id);
    Task<AdminActionResult> UnfeatureAsync(int id);
    Task<AdminActionResult> HideAsync(int id);
    Task<AdminActionResult> UnhideAsync(int id);
}
