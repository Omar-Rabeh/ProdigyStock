using Core.Interfaces.Factories;
using Core.Interfaces.IdentityServices;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Infrastructure.Data.Identity;
using Services.ServiceImplementations.CategoryServices;
using Services.ServiceImplementations.CompanyServices;
using Services.ServiceImplementations.IdentityServices.AddressServices;
using Services.ServiceImplementations.InventoryServices;
using Services.ServiceImplementations.MasterProductServices;
using Services.ServiceImplementations.OrderDetailsServices;
using Services.ServiceImplementations.OrderService;
using Services.ServiceImplementations.ProductServices;
using Services.ServiceImplementations.TransactionServices;
using Services.ServiceImplementations.VariantDimensionServices;
using Services.ServiceImplementations.VariantTypeServices;
using Services.ServiceImplementations.WarehouseServices;
using Shared.Contracts.Identity.Address;
using Shared.Contracts.Inventory;
using Shared.Contracts.Order;
using Shared.Contracts.OrderDetail;
using Shared.Contracts.Transaction;
using Shared.Contracts.VariantDimension;
using Shared.Contracts.Warehouse;

namespace Services.Factories;

public class ServiceFactory <TRequest, TResponse>(IUnitOfWork<AppDbContext> unitOfWork ,IUnitOfWork<AppIdentityDbContext> identityContext ,IUserService userService)
{
    private IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    private IUserService _userService = userService;
    private IUnitOfWork<AppIdentityDbContext> _identityContext = identityContext;
    
    public  IGenericServices<TRequest, TResponse,string> BuildCompanyServices()
        => new CompanyService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<TRequest, TResponse,Guid> BuildCategoryServices()
        => new CategoryService<TRequest, TResponse>(_unitOfWork);
    
    public  IReadGenericServices<TRequest, TResponse,Guid,Guid> BuildMasterProductServices()
        => new MasterProductService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<TRequest, TResponse,Guid> BuildVariantTypeServices()
        => new VariantTypeService<TRequest, TResponse>(_unitOfWork);
    
    public  IReadGenericServices<TRequest, TResponse,Guid,Guid> BuildProductServices()
        => new ProductService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<VariantDimensionOperationsContract, VariantDimensionContract, (Guid ProductId, Guid VariantTypeId)> BuildVariantDimensionServices()
        => new VariantDimensionService<TRequest, TResponse>(_unitOfWork);

    public IGenericServices<WarehouseOperationsContract, WarehouseContract, Guid> BuildWarehouseServices()
        => new WarehouseService(_unitOfWork);
    
    public IGenericServices<InventoryOperationsContract ,InventoryContract,Guid> BuildInventoryServices()
        => new InventoryService(_unitOfWork);

    public IGenericServices<OrderOperationsContract, OrderContract, Guid> BuildOrderServices()
        => new OrderService(_unitOfWork);
    
    public IGenericServices<OrderDetailOperationsContract, OrderDetailContract, Guid> BuildOrderDetailServices()
        => new OrderDetailService(_unitOfWork);
    
    public IGenericServices<TransactionOperationsContract, TransactionContract, Guid> BuildTransactionServices()
        => new TransactionService(_unitOfWork);

    public IReadGenericServices<AddressOperationsContract, AddressContract, int ,string > BuildAddressServices()
        => new AddressService(_identityContext,userService);
    
    /*
    public IGenericServices<TOperations, TContract,Tkey> GetService<TOperations, TContract,Tkey>(IUnitOfWork unitOfWork)
        => ;
    */
    
}