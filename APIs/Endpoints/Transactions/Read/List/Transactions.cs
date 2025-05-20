using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Transaction;

namespace APIs.Endpoints.Transactions.Read.List;

public class Transactions(ServiceFactory<TransactionOperationsContract, TransactionContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<TransactionOperationsContract, TransactionContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.TransactionRoutes.BaseUrl)]
    public async Task<IReadOnlyList<TransactionContract>> Endpoint()
    {

        var services = _serviceFactory.BuildTransactionServices();

        var result = await services.Read();

        return result;
    }
}