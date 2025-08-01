using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Update;

public class Users(IUserService userService) : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpPut(Routes.UserRoutes.Update)]
    public async Task<ActionResult<UserContract> >Endpoint(string userId, RegisterOperationsContract parms)
    {

         await _userService.Edit(userId , parms);
            
        return Ok("Success");
        
    }
}