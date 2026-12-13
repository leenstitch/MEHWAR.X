
using MEHWAR.Core.Entities.Identity;
using MEHWAR.Core.Entities;

public class HousingOwnerProfile
{
    public int UserId { get; set; }

    public int CityId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public City City { get; set; } = null!;
}