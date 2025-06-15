using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Update;
 
public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpPut(Routes.UserAddressRoutes.Update)]
    public async Task<ActionResult> Endpoint( [FromRoute] int addressId,[FromBody] AddressOperationsContract request)
    {
        var services = _serviceFactory.BuildAddressServices();
        
        await services.Update(addressId, request);

        return Ok("Address Updated");
    }
}