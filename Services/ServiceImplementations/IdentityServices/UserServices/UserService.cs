using System.Net;
using Core.Entities.IdentityCycle;
using Core.Exceptions;
using Core.Interfaces.IdentityServices;
using Core.Interfaces.Tokens;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Services.Mapping;
using Shared.Contracts.Identity;

namespace Services.ServiceImplementations.IdentityServices.UserServices;

public class UserService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    ITokenService tokenService) : IUserService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly ITokenService _tokenService = tokenService;
    
    
    
    public async Task<UserContract?> Login( LoginOperationsContract loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        
        if (user is null)
           // return Unauthorized(new ApiResponse(401));
            return null;
        
        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!result.Succeeded)
            
            throw new ResultException("Email Or Password is wrong.", "please try again.", (int)HttpStatusCode.BadRequest);
        var contract = MapperHelper.DomainToContract(user);
        
        var token = await _tokenService.CreateToken(user, _userManager);

        contract.Token = token;
        return contract;
    }

    public async Task<UserContract?> GetUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId) ?? 
                   throw new ResultException("Can't find user by id.","Please, try again.", (int)HttpStatusCode.BadRequest);
        
        
        var contract = MapperHelper.DomainToContract(user);


        return contract;
    }
    public  IReadOnlyList<UserContract> GetUsers()
    {
        var users = _userManager.Users.ToList(); 
        
        var contracts = users.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() ;

        return contracts.Any() ? contracts : [];
    }

    public async Task<UserContract> Register(RegisterOperationsContract parm)
    {
        if (  await CheckEmailExistAsyns(parm.Email) )
            throw new ResultException(" Invalid Email", "Email already exists",(int) HttpStatusCode.NotFound);

        var user = MapperHelper.ContractToDomain(parm);
      //  user.CompanyId = "BRA";
        var userCreated = await _userManager.CreateAsync(user, parm.Password);

        if (!userCreated.Succeeded)
            throw new ResultException("Can't Add User", "please try again", (int)HttpStatusCode.BadRequest);

        return MapperHelper.DomainToContract(user);
    }
    
    public async Task<UserContract> GetCurrentUser( string email ,HttpRequest request)
    {
      //  var email = User.FindFirstValue(ClaimTypes.Email);
      
        var user = await _userManager.FindByEmailAsync(email) 
                   ?? throw new ResultException("Can't Get User", "Please Login First", (int)HttpStatusCode.NotFound);
        
        var token ="";
        
        if (request.Headers.TryGetValue("Authorization", out var authorizationHeader))
        {
            token = authorizationHeader.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);
        }

        
        var userContract = MapperHelper.DomainToContract(user);
        userContract.Token = token;
        return userContract;
        
    }
    
    
    public async Task<bool> CheckEmailExistAsyns(string email)
        => await _userManager.FindByEmailAsync(email) is not null;
}