using System.Net;
using Core.Entities.IdentityCycle;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.IdentityServices;
using Core.Interfaces.Services;
using Core.Interfaces.Tokens;
using Infrastructure.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Services.Factories;
using Services.Mapping;
using Services.ServiceImplementations.CompanyServices;
using Shared.Contracts.Company;
using Shared.Contracts.Identity;

namespace Services.ServiceImplementations.IdentityServices.UserServices;

public class UserService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    ITokenService tokenService
    
   , AppServiceFactory  serviceFactory  
    ) : IUserService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly ITokenService _tokenService = tokenService;
    
  public async Task<string> CheckCompany(string companyId)
  {
      var company =await serviceFactory.BuildCompanyServices()
          .ReadById(companyId);
      
      return company.CompanyId;
  }
    public async Task<UserContract?> Login( LoginOperationsContract loginDto)
    {
       var x =await CheckCompany(loginDto.Company);
       
       var user = await _userManager.FindByEmailAsync(loginDto.Email);

         if (user is null)
             throw new ResultException("Invalid Input : Please Insert Correct Email and Password", $"Not Found Email With {loginDto.Email}",(int) HttpStatusCode.Unauthorized);

         if (user.CompanyId != loginDto.Company)
         {
             throw new ResultException("Invalid Input ", $"The User : {loginDto.Email} not Registerd for Company : {loginDto.Company}",(int) HttpStatusCode.Unauthorized);

         }
         
         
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
        await CheckCompany(parm.Company);
        
        if (  await CheckEmailExistAsyns(parm.Email) )
            throw new ResultException(" Email already exists", "Email already exists",(int) HttpStatusCode.NotFound);

        var user = MapperHelper.ContractToDomain(parm);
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

    public async Task Edit(string userId, RegisterOperationsContract parm)
    {
        CheckCompany(parm.Company);
        var user = await _userManager.FindByIdAsync( userId) 
                   ?? throw new ResultException("Can't Get User", "Please Login First", (int)HttpStatusCode.NotFound);
        
        if (user.CompanyId != parm.Company)
        {
            throw new ResultException("Invalid Input Company  ", $"The User Company not match ",(int) HttpStatusCode.BadRequest);

        }
        
        
        MapperHelper.Update(user, parm);
        var result = await _userManager.UpdateAsync(user);
        
       // var c = await _userManager.ChangePasswordAsync()
        
       if (!result.Succeeded)
           throw new ResultException("Can't Edit User", "please try again", (int)HttpStatusCode.BadRequest);


    }
    
    public async Task DeleteUser(string userId)
    {
        var user = await _userManager.FindByIdAsync( userId) 
                   ?? throw new ResultException("Can't Delete User", $"Not Found user With Id {userId}", (int)HttpStatusCode.NotFound);
        
       
        var result = await _userManager.DeleteAsync(user);
        
        
        if (!result.Succeeded)
            throw new ResultException("Can't Delete User", "please try again", (int)HttpStatusCode.BadRequest);


    }
}