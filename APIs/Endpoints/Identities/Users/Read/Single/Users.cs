using Core.Interfaces.IdentityServices;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Identity;

namespace APIs.Endpoints.Identities.Users.Read.Single;


public class Users(IUserService userService) : SharedApisController
{
    private readonly IUserService _userService  = userService;


    [HttpGet(Routes.UserRoutes.ReadById)]
    public async Task<ActionResult<UserContract>> Endpoint([FromRoute] string  userId)
    {

        var user = await _userService.GetUser(userId);
            
        return Ok(user);
    }
}