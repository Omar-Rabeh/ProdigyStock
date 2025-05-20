using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Transaction;

namespace APIs.Endpoints.Transactions.Read.Single;

public class Transactions(ServiceFactory<TransactionOperationsContract, TransactionContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<TransactionOperationsContract, TransactionContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.TransactionRoutes.ReadById)]
    public async Task<TransactionContract> Endpoint(Guid transactionId )
    {

        var services = _serviceFactory.BuildTransactionServices();
        var result = await services.ReadById(transactionId);

        return result;
    }
}