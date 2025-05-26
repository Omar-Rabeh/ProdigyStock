using Core.Specifications;

namespace Core.Entities.Transactions.Specifications;

public class TransactionSpecifications : Specification<Transaction>
{
    public TransactionSpecifications() : base()
    {
        Includes.Add(x=> x.Product);
        Includes.Add(x=> x.OrderDetail);
        Includes.Add(x=> x.Warehouse);

    }
}