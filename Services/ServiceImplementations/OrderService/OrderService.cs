using System.Net;
using Core.Entities.Orders;
using Core.Entities.Orders.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Order;

namespace Services.ServiceImplementations.OrderService;

public class OrderService(IUnitOfWork<AppDbContext> unitOfWork) : IGenericServices<OrderOperationsContract,OrderContract,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    public async ValueTask<OrderOperationsContract> Create(OrderOperationsContract contract)
    {
        var order = MapperHelper.ContractToDomain(contract);
        order.OrderId = Guid.NewGuid();
       await _unitOfWork.Repository<Order>().AddAsync(order);
       var result =await _unitOfWork.CompleteAsync();
       
       if(result != 1 )
           throw new ApplicationException("Failed to add order");
       
       return contract;
    }

    public async ValueTask<IReadOnlyList<OrderContract>> Read()
    {
        var data = await _unitOfWork.Repository<Order>().GetAllAsync(new OrderSpecifications());
        var result = data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly()
            : new List<OrderContract>().AsReadOnly();
        
        return result;
    }

    public async ValueTask<OrderContract> ReadById(Guid contractId)
    {
        var order = await GetOrder(contractId);
        
        var result = MapperHelper.DomainToContract(order);
        return result;
    }

    public async ValueTask Update(Guid contractId, OrderOperationsContract contract)
    {
        var order = await GetOrder(contractId);
        
        MapperHelper.UpdateOrder( order ,contract);
        
        _unitOfWork.Repository<Order>().Update(order);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Update Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var order = await GetOrder(contractId);
        _unitOfWork.Repository<Order>().Delete(order);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Delete Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }
    private async Task<Order> GetOrder(Guid orderId)
    {
        var order = await _unitOfWork.Repository<Order>().GetAsync(new SingleOrderSpecifications(orderId)) ?? 
                        throw new ResultException("Can't Find order",$"not found order with Id: {orderId}",(int)HttpStatusCode.NotFound);

        return order;
    }
}