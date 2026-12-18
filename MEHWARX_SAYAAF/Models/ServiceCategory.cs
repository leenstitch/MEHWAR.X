namespace MEHWARX_SAYAAF.Models;

public class ServiceCategory
{
    public int ServiceCategoryId { get; set; }

    public string Name { get; set; } = null!;

    // Navigation Properties

    public ICollection<Service> Services { get; set; }
        = new List<Service>();
}