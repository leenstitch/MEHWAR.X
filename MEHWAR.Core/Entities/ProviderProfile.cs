using MEHWAR.Core.Entities.Identity;
namespace MEHWAR.Core.Entities;

public class ProviderProfile
{
    public int UserId { get; set; }

    public int CityId { get; set; }

    public int ServiceCategoryId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public City City { get; set; } = null!;

    public ServiceCategory ServiceCategory { get; set; } = null!;
}