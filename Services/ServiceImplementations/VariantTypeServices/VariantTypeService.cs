using System.Net;
using Core.Entities.VariantTypes;
using Core.Entities.VariantTypes.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.VariantType;

namespace Services.ServiceImplementations.VariantTypeServices;

public class VariantTypeService<TRequest, TResponse>(IUnitOfWork<AppDbContext> unitOfWork) : IGenericServices<TRequest, TResponse,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;

    public async ValueTask<TRequest> Create(TRequest contract)
    {
        var  dataContract = contract as VariantTypeOperationsContract
                            ?? throw new ResultException("variant Type Not Created",
                                $"the {nameof(VariantTypeOperationsContract)} Can't Be null is null",
                                400);
        
        var variantType = MapperHelper.ContractToDomain(dataContract);
       // category.CategoryId = Guid.NewGuid();
       variantType.CreatedOn = DateTimeOffset.Now;
        
        await _unitOfWork.Repository<VariantType>().AddAsync(variantType);
        var result = await _unitOfWork.CompleteAsync();
        return result < 1 ? throw new ResultException("Mapper is not Created", "", 400)
            :contract;
        
    }

    public async ValueTask<IReadOnlyList<TResponse>> Read()
    {
        var spec = new VariantTypeSpecification();
        
        var repository =  _unitOfWork.Repository<VariantType>();

        var data = await repository.GetAllAsync(spec);

        return data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() as dynamic
            : new List<TResponse>().AsReadOnly();
    }

    public async ValueTask<TResponse> ReadById(Guid contractId)
    {
        var variant = await GetVariantById(contractId);
        var data = MapperHelper.DomainToContract(variant);

        return data as dynamic;
    }

    public async ValueTask Update(Guid contractId, TRequest contract)
    {
        var variant = await GetVariantById(contractId);
        var operations = contract as VariantTypeOperationsContract;
        
        variant.Name = operations!.Name;
        
        
        var variantRepository =  _unitOfWork.Repository<VariantType>();
        variantRepository.Update(variant);
        var result = await _unitOfWork.CompleteAsync();

        if (result != 1)
            throw new ResultException("Mapper is not Updated", "", 400);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var variant = await GetVariantById(contractId);
        var variantRepository =  _unitOfWork.Repository<VariantType>();
        variantRepository.Delete(variant);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result != 1)
            throw new ResultException("variant is not Deleted", "", 400);
    }
    
    private async  ValueTask<VariantType>  GetVariantById(Guid variantId)
    {
        var spec = new VariantTypeSpecification(variantId);

        var variant = await _unitOfWork.Repository<VariantType>().GetAsync(spec);
        
        if (variant is null)
            throw new ResultException("can't get variant type Id",$"Not Found variant  with Id: {variantId}",(int)HttpStatusCode.NotFound);
        
        return variant;
    }
}