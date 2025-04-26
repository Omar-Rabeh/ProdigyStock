using Core.Interfaces.Factories;
using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Company;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Create;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract,MasterProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = serviceFactory;

    [HttpPost(Routes.MasterProductRoutes.BaseUrl)]
    public async Task<MasterProductOperationsContract> Create(MasterProductOperationsContract parms)
    {
        var services = _serviceFactory.BuildMasterProductServices();
        var data = await services.Create(parms);
        
        return data;
    }
}