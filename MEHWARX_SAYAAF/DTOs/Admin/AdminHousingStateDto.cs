using MEHWARX_SAYAAF.Models.Enums;

namespace MEHWARX_SAYAAF.DTOs.Admin
{
    public class AdminHousingStateDto : AdminListingStateDto
    {
        public bool IsVerified { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}
