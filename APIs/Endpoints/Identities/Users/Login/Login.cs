using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Login;

//public class Login(IUserService userService) : SharedApisController
public class Login(IdentityServiceFactory factory) : SharedApisController
{
    //private readonly IUserService _userService  = userService;
    private readonly IdentityServiceFactory _factory  = factory;


    [HttpPost(Routes.UserRoutes.Login)]
    public async Task<ActionResult<UserContract>> Endpoint([FromBody] LoginOperationsContract parm)
    {
        var _userService = _factory.BuildUserServices();

        var user = await _userService.Login(parm);
            

        return Ok(user);
    }
}