using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Identity.Address;

namespace APIs.Endpoints.Identities.Addresses.Users.Read.Single;

public class Addresses(ServiceFactory<AddressOperationsContract, AddressContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<AddressOperationsContract, AddressContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.UserAddressRoutes.ReadByIdByUserId)]
    public async Task<AddressContract> Endpoint([FromRoute] string userId , [FromRoute] int addressId)
    {

        var result = await _serviceFactory.BuildAddressServices().ReadSingleByParentId(addressId , userId);

        return (result);
    }
}