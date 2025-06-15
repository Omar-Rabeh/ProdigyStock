using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Users.Update;

public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpPut(Routes.UserAddressRoutes.UpdateUserId)]
    public async Task<ActionResult> Endpoint([ FromBody] string userId , [FromRoute] int addressId)
    {

         await _serviceFactory.BuildAddressServices().UpdateParentId(addressId , userId);

        return Ok("address updated");
    }
}