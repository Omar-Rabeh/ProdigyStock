using System.Net;
using System.Security.Claims;
using Core.Exceptions;
using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.CurrentUser;

public class CurrentUser(IUserService userService) : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpGet(Routes.UserRoutes.CurrentUser)]
    public async Task<ActionResult<UserContract>> Endpoint([FromBody] LoginOperationsContract parm)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ??
                    throw new ResultException("Invalid Get Cuurent User","Please Login First",(int) HttpStatusCode.NotFound);

        var user = await _userService.GetCurrentUser(email,Request);
            

        return Ok(user);
    }
}
