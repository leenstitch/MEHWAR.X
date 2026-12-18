
namespace MEHWARX_SAYAAF.Models;

public class HousingOwnerProfile
{
    public int UserId { get; set; }

    public int CityId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public City City { get; set; } = null!;
}