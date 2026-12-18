namespace MEHWARX_SAYAAF.DTOs.Users;

public class CurrentUserDto
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string ? Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string Role { get; set; } = null!;
}
