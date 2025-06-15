using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Read.Single;

public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.UserAddressRoutes.ReadById)]
    public async Task<AddressContract> Endpoint( [FromRoute] int addressId)
    {

        var services = _serviceFactory.BuildAddressServices();
        
        var result = await services.ReadById(addressId);

        return (result);
    }
}