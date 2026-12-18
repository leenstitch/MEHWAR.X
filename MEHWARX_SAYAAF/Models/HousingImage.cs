namespace MEHWARX_SAYAAF.Models;

public class HousingImage
{
    public int ImageId { get; set; }

    public int HousingId { get; set; }

    public string? ImageUrl { get; set; } = null!;

    public string? PublicId { get; set; } = null!;

    public bool IsCover { get; set; } = false;

    public int? DisplayOrder { get; set; }

    // Navigation Property

    public HousingListing HousingListing { get; set; } = null!;
}