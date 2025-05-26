using Core.Specifications;

namespace Core.Entities.Transactions.Specifications;

public class SingleTransactionSpecifications : Specification<Transaction>
{
    public SingleTransactionSpecifications(Guid transactionId):base( X => X.TransactionId == transactionId)
    {
        Includes.Add(x=> x.Product);
        Includes.Add(x=> x.OrderDetail);
        Includes.Add(x=> x.Warehouse);
    }
}