using Microsoft.AspNetCore.Identity;

namespace CafeMenu.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}