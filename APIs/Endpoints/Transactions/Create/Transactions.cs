using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Transaction;

namespace APIs.Endpoints.Transactions.Create;


public class Transactions(ServiceFactory<TransactionOperationsContract, TransactionContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<TransactionOperationsContract, TransactionContract> _serviceFactory = serviceFactory;


    [HttpPost(Routes.TransactionRoutes.BaseUrl)]
    public async Task<TransactionOperationsContract> Endpoint([FromBody] TransactionOperationsContract parm)
    {

        var services = _serviceFactory.BuildTransactionServices();

        var result = await services.Create(parm);

        return result;
    }
}