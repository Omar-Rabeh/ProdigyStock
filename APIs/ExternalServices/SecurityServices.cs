using System.Text;
using Core.Entities.IdentityCycle;
using Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace APIs.ExternalServices;

public static class SecurityServices
{
    public static IServiceCollection AddSecurityServices(this IServiceCollection services , IConfiguration configuration)
    {
       // services.AddScoped<ITokenService, TokenService>();
        services.AddIdentity<AppUser, IdentityRole>(option =>
        {
            option.Password.RequireDigit = true;
            option.Password.RequireLowercase = true;
            option.Password.RequireUppercase = true;
            option.Password.RequireNonAlphanumeric = true;
        })
            .AddEntityFrameworkStores<AppIdentityDbContext>();
        
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(option =>
        {
            option.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
            
                ValidIssuer = configuration["JWT:ValidIssuer"],
                ValidAudience = configuration["JWT:ValidAudience"],
                IssuerSigningKey = new SymmetricSecurityKey(  Encoding.UTF32.GetBytes(configuration["JWT:KEYA"]) )
            };
        });
        
        return services;
    }

}