using System.Net;
using Core.Entities.Products;
using Core.Entities.Products.Specifications;
using Core.Entities.VariantDimensions;
using Core.Entities.VariantDimensions.Specifications;
using Core.Entities.VariantTypes;
using Core.Entities.VariantTypes.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.VariantDimension;

namespace Services.ServiceImplementations.VariantDimensionServices;

public class
    VariantDimensionService<TRequest, TResponse>(IUnitOfWork<AppDbContext> unitOfWork)
    : IGenericServices<VariantDimensionOperationsContract,
        VariantDimensionContract, (Guid ProductId, Guid VariantTypeId)>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;

    public async ValueTask<VariantDimensionOperationsContract> Create(VariantDimensionOperationsContract contract)
    {
        // Check Product 
        var product = await _unitOfWork.Repository<Product>()
                          .GetAsync(new SingleProductSpecifications(contract.ProductId)) ??
                      throw new ResultException("Can't find product", "Please check productId",
                          (int)HttpStatusCode.BadRequest);

        // Check Type
        var variantType = await _unitOfWork.Repository<VariantType>()
                              .GetAsync(new VariantTypeSpecification(contract.VariantTypeId)) ??
                          throw new ResultException("Can't find variant Type", "Please check Variant Id",
                              (int)HttpStatusCode.BadRequest);
        // check Product and type is already  exist
        var variantDimension = MapperHelper.ContractToDomain(contract);
        variantDimension.Product = product;
        variantDimension.VariantType = variantType;

        // check Product and type is already  exist
        await _unitOfWork.Repository<VariantDimension>().AddAsync(variantDimension);

        // save change 
        var result = await _unitOfWork.CompleteAsync();

        return contract;
    }

    public async ValueTask<IReadOnlyList<VariantDimensionContract>> Read()
    {
        var data = await _unitOfWork.Repository<VariantDimension>().GetAllAsync(new VariantDimensionSpecification());
        var result = data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly();

        return result.Any() ? result : new List<VariantDimensionContract>();
    }

    public async ValueTask<VariantDimensionContract> ReadById((Guid ProductId, Guid VariantTypeId) contractId)
    {
        var variantDimension = await _unitOfWork.Repository<VariantDimension>()
                                   .GetAsync(new VariantDimensionSpecification(contractId.ProductId,
                                       contractId.VariantTypeId))
                               ?? throw new ResultException("Not found variant dimension", "Please check Variant Id",
                                   (int)HttpStatusCode.NotFound);

        return MapperHelper.DomainToContract(variantDimension);
    }


    public async ValueTask Update((Guid ProductId, Guid VariantTypeId) contractId,
        VariantDimensionOperationsContract contract)
    {
        var variantDimension    = await _unitOfWork.Repository<VariantDimension>()
                                   .GetAsync(new VariantDimensionSpecification(contractId.ProductId,
                                       contractId.VariantTypeId))
                               ?? throw new ResultException("Not found variant dimension", "Please check Variant Id",
                                   (int)HttpStatusCode.NotFound);

        variantDimension.Value = contract.Value;
        _unitOfWork.Repository<VariantDimension>().Update(variantDimension);
        var result = await _unitOfWork.CompleteAsync();


    }

    public async ValueTask Delete((Guid ProductId, Guid VariantTypeId) contractId)
    {
        var variantDimension = await _unitOfWork.Repository<VariantDimension>()
                                   .GetAsync(new VariantDimensionSpecification(contractId.ProductId,
                                       contractId.VariantTypeId))
                               ?? throw new ResultException("Not found variant dimension", "Please check Variant Id",
                                   (int)HttpStatusCode.NotFound);

        _unitOfWork.Repository<VariantDimension>().Delete(variantDimension);
        var result = await _unitOfWork.CompleteAsync();

    }

    // Pizza - Size - {Small}
    // read by ProductId List Of Variant value // coming soon  just we can create custom Cerifications0
    
    // Update Parent 
}