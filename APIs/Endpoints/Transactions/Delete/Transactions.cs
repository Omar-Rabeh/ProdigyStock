using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Transaction;

namespace APIs.Endpoints.Transactions.Delete;

public class Transactions(ServiceFactory<TransactionOperationsContract, TransactionContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<TransactionOperationsContract, TransactionContract> _serviceFactory = serviceFactory;


    [HttpDelete(Routes.TransactionRoutes.Delete)]
    public async Task<ActionResult> Endpoint([FromRoute]Guid transactionId )
    {
        var services = _serviceFactory.BuildTransactionServices();
        await services.Delete(transactionId);

        return Ok("transaction deleted");
    }
}