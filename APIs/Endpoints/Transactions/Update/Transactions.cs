using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Transaction;

namespace APIs.Endpoints.Transactions.Update;


public class TransactionsTransactions(ServiceFactory<TransactionOperationsContract, TransactionContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<TransactionOperationsContract, TransactionContract> _serviceFactory = serviceFactory;


    [HttpPut(Routes.TransactionRoutes.Update)]
    public async Task<ActionResult> Endpoint([FromRoute]Guid transactionId,[FromBody]TransactionOperationsContract transaction )
    {
        var services = _serviceFactory.BuildTransactionServices();
        await services.Update(transactionId,transaction);

        return Ok("Transaction updated");
    }
}