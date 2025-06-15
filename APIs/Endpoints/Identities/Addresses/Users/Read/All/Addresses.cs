using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Users.Read.All;

public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.UserAddressRoutes.ReadByUserId)]
    public async Task<IReadOnlyList<AddressContract>> Endpoint([FromRoute] string userId)
    {
        var result = await _serviceFactory.BuildAddressServices()
            .ReadByParentId(userId);
        
        return (result);

    }
}