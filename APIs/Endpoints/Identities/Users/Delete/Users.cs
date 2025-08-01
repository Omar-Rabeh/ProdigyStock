using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Delete;

public class Users(IUserService userService) : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpDelete(Routes.UserRoutes.Delete)]
    public async Task<ActionResult<UserContract> >Endpoint([FromRoute]string userId)
    {

        await _userService.DeleteUser(userId);
            
        return Ok("Success");
        
    }
}