using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Read.All;

public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.UserAddressRoutes.BaseUrl)]
    public async Task<IReadOnlyList<AddressContract>> Endpoint()
    {
        var services = _serviceFactory.BuildAddressServices();
        var result = await services.Read();
        return (result);
    }
}