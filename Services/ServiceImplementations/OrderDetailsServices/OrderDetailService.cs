using System.Net;
using Core.Entities.OrderDetails;
using Core.Entities.OrderDetails.Specifications;
using Core.Entities.Orders;
using Core.Entities.Orders.Specifications;
using Core.Entities.Products;
using Core.Entities.Products.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.OrderDetail;

namespace Services.ServiceImplementations.OrderDetailsServices;

public class OrderDetailService(IUnitOfWork<AppDbContext> unitOfWork) :IGenericServices<OrderDetailOperationsContract, OrderDetailContract,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    public async ValueTask<OrderDetailOperationsContract> Create(OrderDetailOperationsContract contract)
    {
        var order = await _unitOfWork.Repository<Order>().GetAsync(new SingleOrderSpecifications(contract.OrderId)) 
                    ?? throw new ResultException("Order not found",$"not found OrderId:{contract.OrderId}",(int)HttpStatusCode.NotFound);

        var product = await _unitOfWork.Repository<Product>().GetAsync(new SingleProductSpecifications(contract.ProductId)) 
                      ?? throw new ResultException("Product not found",$"not found ProductId:{contract.ProductId}",(int)HttpStatusCode.NotFound);
        
        var orderDetail = MapperHelper.ContractToDomain(contract);
        
        orderDetail.Order = order;
        orderDetail.Product = product;
        orderDetail.OrderDetailId = Guid.NewGuid();
        await _unitOfWork.Repository<OrderDetail>().AddAsync(orderDetail);

        var result = await _unitOfWork.CompleteAsync();
        return contract;
    }

    public async ValueTask<IReadOnlyList<OrderDetailContract>> Read()
    {
        var data = await _unitOfWork.Repository<OrderDetail>().GetAllAsync(new OrderDetailsSpecifications());
        
        var result = data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() 
                    : new List<OrderDetailContract>().AsReadOnly();

        return result;
    }

    public async ValueTask<OrderDetailContract> ReadById(Guid contractId)
    {
        var orderDetail = await GetOrderDetail(contractId);
        
        var result = MapperHelper.DomainToContract(orderDetail);
        return result;
    }

    public async ValueTask Update(Guid contractId, OrderDetailOperationsContract contract)
    {
        var orderDetail = await GetOrderDetail(contractId);
        
        MapperHelper.UpdateOrderDetails(orderDetail , contract );
        
        _unitOfWork.Repository<OrderDetail>().Update(orderDetail);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Update Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
        
    }

    public async ValueTask Delete(Guid contractId)
    {
        var orderDetail = await GetOrderDetail(contractId);
        _unitOfWork.Repository<OrderDetail>().Delete(orderDetail);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Delete Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }
    
    private async Task<OrderDetail> GetOrderDetail(Guid orderDetailId)
    {
        var orderDetail = await _unitOfWork.Repository<OrderDetail>().GetAsync(new SingleOrderDetailsSpecifications(orderDetailId)) ?? 
                           throw new ResultException("Can't Find Order Detail",$"not found Order Detail with Id: {orderDetailId}",(int)HttpStatusCode.NotFound);

        return orderDetail;
    }
}