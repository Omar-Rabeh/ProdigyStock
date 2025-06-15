using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Create;

public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpPost(Routes.UserAddressRoutes.BaseUrl)]
    public async Task<AddressOperationsContract> Endpoint( [FromBody] AddressOperationsContract parm)
    {

        var services = _serviceFactory.BuildAddressServices();
        
        var result = await services.Create(parm);

        return (result);
    }
}