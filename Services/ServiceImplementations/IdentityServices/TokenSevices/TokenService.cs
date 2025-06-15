using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.Entities.IdentityCycle;
using Core.Interfaces.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Services.ServiceImplementations.IdentityServices.TokenSevices;


public class TokenService: ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public async Task<string> CreateToken(AppUser user, UserManager<AppUser> userManager)
    {
        var authClaims = new List<Claim>
        {
            new Claim(ClaimTypes.GivenName, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
        };
        
        var roles = await userManager.GetRolesAsync(user);
        
        if (roles.Any())
        {
            foreach (var role in roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }
        }
        
        // generate key 
        var key = new SymmetricSecurityKey(  Encoding.UTF32.GetBytes(_configuration["JWT:KEYA"]) );

        
        var Token = new JwtSecurityToken(
            issuer:_configuration["JWT:ValidIssuer"],
            audience:_configuration["JWT:ValidAudience"],
            expires:DateTime.Now.AddDays( double.Parse(_configuration["JWT:DurationInDays"]) ),
            claims:authClaims,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
        );
        
        return new JwtSecurityTokenHandler().WriteToken(Token);
    }
}
