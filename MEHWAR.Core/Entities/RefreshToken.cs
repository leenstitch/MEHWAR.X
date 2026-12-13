using MEHWAR.Core.Entities.Identity;

namespace MEHWAR.Core.Entities;

public class RefreshToken
{
    public long RefreshTokenId { get; set; }              // تغير
    public int UserId { get; set; }
    public string TokenHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByTokenHash { get; set; }      // جديد

    public ApplicationUser User { get; set; } = null!;
}