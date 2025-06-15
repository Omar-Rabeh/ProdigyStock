using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Delete;
 
public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpDelete(Routes.UserAddressRoutes.Delete)]
    public async Task<ActionResult> Endpoint( [FromRoute] int addressId)
    {
        var services = _serviceFactory.BuildAddressServices();
        
         await services.Delete(addressId);

        return Ok("Address deleted");
    }
}