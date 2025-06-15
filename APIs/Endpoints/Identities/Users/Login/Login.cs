using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Login;

public class Login(IUserService userService) : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpPost(Routes.UserRoutes.Login)]
    public async Task<ActionResult<UserContract>> Endpoint([FromBody] LoginOperationsContract parm)
    {

        var user = await _userService.Login(parm);
            

        return Ok(user);
    }
}