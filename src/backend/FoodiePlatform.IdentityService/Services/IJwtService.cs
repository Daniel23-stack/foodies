using FoodiePlatform.IdentityService.Models;

namespace FoodiePlatform.IdentityService.Services;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
}

