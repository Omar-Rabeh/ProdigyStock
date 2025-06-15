using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Read.All;


public class Users(IUserService userService) : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpGet(Routes.UserRoutes.BaseUrl)]
    public ActionResult<UserContract> Endpoint()
    {

        var user =  _userService.GetUsers();
            
        return Ok(user);
    }
}