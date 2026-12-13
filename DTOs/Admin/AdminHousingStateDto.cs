namespace YourProject.DTOs.Admin;

public class AdminHousingStateDto : AdminListingStateDto
{
    public bool IsVerified { get; set; }
    public DateTime? VerifiedAt { get; set; }
}
