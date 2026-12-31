using Microsoft.AspNetCore.Identity;

namespace BlockManager.Data;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public DateTime? LastSignIn { get; set; }
    public bool IsBlocked { get; set; }
}