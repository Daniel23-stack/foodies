using FoodiePlatform.Shared.Common.Enums;
using Microsoft.AspNetCore.Identity;

namespace FoodiePlatform.IdentityService.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public UserType UserType { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

