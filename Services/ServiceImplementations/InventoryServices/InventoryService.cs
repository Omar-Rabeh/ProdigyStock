using System.Net;
using Core.Entities.Inventories;
using Core.Entities.Inventories.Specifications;
using Core.Entities.Products;
using Core.Entities.Products.Specifications;
using Core.Entities.Warehouses;
using Core.Entities.Warehouses.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Inventory;

namespace Services.ServiceImplementations.InventoryServices;

public class InventoryService(IUnitOfWork<AppDbContext> unitOfWork) : IGenericServices<InventoryOperationsContract ,InventoryContract,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork  = unitOfWork;
    public async ValueTask<InventoryOperationsContract> Create(InventoryOperationsContract contract)
    {
        var repository  = _unitOfWork.Repository<Inventory>();
        
        var product = await _unitOfWork.Repository<Product>().GetAsync(new SingleProductSpecifications(contract.ProductId)) 
            ?? throw new ResultException("Product not found",$"not found ProductId:{contract.ProductId}",(int)HttpStatusCode.NotFound);
        
        
        var warehouse = await _unitOfWork.Repository<Warehouse>().GetAsync(new WarehouseSpecifications(contract.WarehouseId)) 
                      ?? throw new ResultException("Warehouse not found",$"not found WarehouseId:{contract.WarehouseId}",(int)HttpStatusCode.NotFound);
        
        var inventory = MapperHelper.ContractToDomain(contract);
        inventory.InventoryId = Guid.NewGuid();
        inventory.Product = product;
        inventory.Warehouse = warehouse;
        
        await repository.AddAsync(inventory);
        var result = await _unitOfWork.CompleteAsync();
        return result == 1 ? contract : throw new ResultException("Error During Create creating inventory","Please Check Input", (int)HttpStatusCode.BadRequest );
    }

    public async ValueTask<IReadOnlyList<InventoryContract>> Read()
    {
        var data = await _unitOfWork.Repository<Inventory>().GetAllAsync(new InventorySpecifications());
        var result = data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly()
            : new List<InventoryContract>().AsReadOnly();
        
        return result;
    }

    public async ValueTask<InventoryContract> ReadById(Guid contractId)
    {
        var inventory = await GetInventory(contractId);
        
        var result = MapperHelper.DomainToContract(inventory);
        return result;
    }

    public async ValueTask Update(Guid contractId, InventoryOperationsContract contract)
    {
        var inventory = await GetInventory(contractId);
        
        MapperHelper.UpdateInventory(contract , inventory );
        
         _unitOfWork.Repository<Inventory>().Update(inventory);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Update Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var inventory = await GetInventory(contractId);
        _unitOfWork.Repository<Inventory>().Delete(inventory);
        var result = await _unitOfWork.CompleteAsync();
        if (result != 1)
            throw new ResultException("Delete Failed", "Please Check Operations",(int)HttpStatusCode.InternalServerError);
    }

    private async Task<Inventory> GetInventory(Guid inventoryId)
    {
        var inventory = await _unitOfWork.Repository<Inventory>().GetAsync(new SingleInventorySpecifications(inventoryId)) ?? 
                        throw new ResultException("Can't Find Inventory",$"not found inventory with Id: {inventoryId}",(int)HttpStatusCode.NotFound);

        return inventory;
    }
}