using System.Net;
using Core.Entities.OrderDetails;
using Core.Entities.OrderDetails.Specifications;
using Core.Entities.Products;
using Core.Entities.Products.Specifications;
using Core.Entities.Transactions;
using Core.Entities.Transactions.Specifications;
using Core.Entities.Warehouses;
using Core.Entities.Warehouses.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Transaction;

namespace Services.ServiceImplementations.TransactionServices;

public class TransactionService(IUnitOfWork<AppDbContext> unitOfWork) : IGenericServices<TransactionOperationsContract, TransactionContract,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    public async ValueTask<TransactionOperationsContract> Create(TransactionOperationsContract contract)
    {
        var product = await _unitOfWork.Repository<Product>().GetAsync(new SingleProductSpecifications(contract.ProductId)) 
                      ?? throw new ResultException("Product not found",$"not found ProductId:{contract.ProductId}",(int)HttpStatusCode.NotFound);
        
        var orderDetail = await _unitOfWork.Repository<OrderDetail>().GetAsync(new SingleOrderDetailsSpecifications(contract.OrderDetailId)) 
                          ?? throw new ResultException("Order Detail not found",$"not found ProductId:{contract.OrderDetailId}",(int)HttpStatusCode.NotFound);
       
        var warhouse = await _unitOfWork.Repository<Warehouse>().GetAsync(new WarehouseSpecifications(contract.WarehouseId)) 
                          ?? throw new ResultException("Warehouse not found",$"not found WarehouseId:{contract.WarehouseId}",(int)HttpStatusCode.NotFound);

        var transaction = MapperHelper.ContractToDomain(contract);
        transaction.TransactionId = Guid.NewGuid();
        transaction.OrderDetail = orderDetail;
        transaction.Product     = product;
        transaction.Warehouse   = warhouse;
        
        var repository  = _unitOfWork.Repository<Transaction>();

        await repository.AddAsync(transaction);
        var result = await _unitOfWork.CompleteAsync();
        return result == 1 ? contract : throw new ResultException("Error During Create creating Transaction","Please Check Input", (int)HttpStatusCode.BadRequest );
    
    }

    public async ValueTask<IReadOnlyList<TransactionContract>> Read()
    {
        var data = await _unitOfWork.Repository<Transaction>().GetAllAsync(new TransactionSpecifications());
        var result = data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly()
            : new List<TransactionContract>().AsReadOnly();
        
        return result;
    }

    public async ValueTask<TransactionContract> ReadById(Guid contractId)
    {
        var transaction = await GetTransaction(contractId);
        
        var result = MapperHelper.DomainToContract(transaction);
        return result;
    }

    public async ValueTask Update(Guid contractId, TransactionOperationsContract contract)
    {       
        var transaction = await GetTransaction(contractId);
        MapperHelper.UpdateTransaction( transaction,contract );
        
        _unitOfWork.Repository<Transaction>().Update(transaction);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Update Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var transaction = await GetTransaction(contractId);
        _unitOfWork.Repository<Transaction>().Delete(transaction);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Delete Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }
    
    private async Task<Transaction> GetTransaction(Guid transactionId)
    {
        var transaction = await _unitOfWork.Repository<Transaction>().GetAsync(new SingleTransactionSpecifications(transactionId)) ?? 
                          throw new ResultException("Can't Find Transaction",$"not found transaction with Id: {transactionId}",(int)HttpStatusCode.NotFound);

        return transaction;
    }
}