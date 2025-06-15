using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Register;


public class Register(IUserService userService)
    : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpPost(Routes.UserRoutes.Register)]
    public async Task<ActionResult<UserContract>> Endpoint([FromBody] RegisterOperationsContract parm)
    {

       var user = await _userService.Register(parm);


        return Ok(user);
    }
}