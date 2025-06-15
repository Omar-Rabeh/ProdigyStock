using Core.Entities.IdentityCycle;
using Microsoft.AspNetCore.Identity;

namespace Core.Interfaces.Tokens;

public interface ITokenService
{
    public Task<string> CreateToken(AppUser user, UserManager<AppUser> userManager);

}