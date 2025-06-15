using System.Net;
using Core.Entities.Warehouses;
using Core.Entities.Warehouses.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Warehouse;

namespace Services.ServiceImplementations.WarehouseServices;

public class WarehouseService(IUnitOfWork<AppDbContext> _unitOfWork) : IGenericServices<WarehouseOperationsContract,WarehouseContract,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = _unitOfWork;
    public async ValueTask<WarehouseOperationsContract> Create(WarehouseOperationsContract contract)
    {
        var warehouse = MapperHelper.ContractToDomain(contract);
        await _unitOfWork.Repository<Warehouse>().AddAsync(warehouse);
        var result = await _unitOfWork.CompleteAsync();
        
        return contract;
    }
    public async ValueTask<IReadOnlyList<WarehouseContract>> Read()
    {
        var data = await _unitOfWork.Repository<Warehouse>().GetAllAsync(new WarehouseSpecifications());
        var result = data.Any() ?data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly()
                                : new List<WarehouseContract>().AsReadOnly();
        
        return result;
    }
    public async ValueTask<WarehouseContract> ReadById(Guid contractId)
    {
        var data = await _unitOfWork.Repository<Warehouse>().GetAsync(new WarehouseSpecifications(contractId)) ??
                  throw new ResultException("Warehouse does not exist","Please, check if warehouse exists",(int)HttpStatusCode.NotFound);
        return MapperHelper.DomainToContract(data);
    }

    public async ValueTask Update(Guid contractId, WarehouseOperationsContract contract)
    {
        var data = await _unitOfWork.Repository<Warehouse>().GetAsync(new WarehouseSpecifications(contractId)) ??
                   throw new ResultException("Warehouse does not exist","Please, check if warehouse exists",(int)HttpStatusCode.NotFound);
        
        MapperHelper.UpdateWarehouse(data, contract);
        _unitOfWork.Repository<Warehouse>().Update(data);
        
        var result = await _unitOfWork.CompleteAsync();
    }
    
    public async ValueTask Delete(Guid contractId)
    {
        var data = await _unitOfWork.Repository<Warehouse>().GetAsync(new WarehouseSpecifications(contractId)) ??
                  throw new ResultException("Warehouse does not exist","Please, check if warehouse exists",(int)HttpStatusCode.NotFound);
        _unitOfWork.Repository<Warehouse>().Delete(data);
        
        var result = await _unitOfWork.CompleteAsync();
        
    }
}

