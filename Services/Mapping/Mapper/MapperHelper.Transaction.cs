using System.Net;
using Core.Entities.Transactions;
using Services.Exceptions;
using Shared.Contracts.Transaction;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static Transaction ContractToDomain(TransactionOperationsContract contract)
        => new Transaction()
        {
        
            Quantity         = contract.Quantity,  
            EmployeeId       = contract.EmployeeId,
             TransactionType  = Enum.TryParse<TransactionType>(contract.TransactionType,true,out var transactionType) 
                                        ? transactionType 
                                        : throw new ResultException("not Found transaction type","Please check transaction type",(int)HttpStatusCode.BadRequest),
            TransactionDate  = contract.TransactionDate,
            Notes            = contract.Notes
        };
    
    public static TransactionContract DomainToContract(Transaction contract)
        => new TransactionContract()
        {
            TransactionId   = contract.TransactionId,
            OrderDetailId   = contract.OrderDetail is not null ? contract.OrderDetail.OrderDetailId : Guid.Empty,
            ProductId       = contract.Product is not null     ? contract.Product.ProductId         : Guid.Empty,
            WarehouseId     = contract.Warehouse is not null   ? contract.Warehouse.WarehouseId     : Guid.Empty,
            EmployeeId      = contract.EmployeeId,
            Quantity        = contract.Quantity,  
            TransactionType = contract.TransactionType.ToString(),
            TransactionDate = contract.TransactionDate,
            Notes           = contract.Notes
            
        };
    
    public static void UpdateTransaction( Transaction transaction , TransactionOperationsContract contract)
    {
        transaction.Quantity = contract.Quantity;
        transaction.EmployeeId = contract.EmployeeId;
        
        transaction.TransactionDate = contract.TransactionDate;
        
        transaction.TransactionType =
            Enum.TryParse<TransactionType>(contract.TransactionType, true, out var transactionType)
                ? transactionType
                : throw new ResultException("not Found transaction type", "Please check transaction type",
                    (int)HttpStatusCode.BadRequest);
       
        transaction.Notes =contract.Notes;
    }
    
}
