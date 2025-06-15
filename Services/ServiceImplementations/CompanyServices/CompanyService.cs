using System.Net;
using Core.Entities.Companies;
using Core.Entities.Companies.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Company;

namespace Services.ServiceImplementations.CompanyServices;

public class CompanyService<TRequest, TResponse>(IUnitOfWork<AppDbContext> unitOfWork) : IGenericServices<TRequest, TResponse,string>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    
    
    public async ValueTask<TRequest> Create(TRequest contract)
    {
        var operations = contract as CompanyOperationsContract 
                        ?? throw new ResultException("Mapper Not Created",
                                                           $"the {nameof(CompanyOperationsContract)} Can't Be null is null",
                                                           400);
        
        
        var company = MapperHelper.ContractToDomain(operations!);
        await _unitOfWork.Repository<Company>().AddAsync(company);

       var result = await _unitOfWork.CompleteAsync();
       
       
       //todo need handel result < 1 :: 
       
       
        return result < 1 ? throw new ResultException("Mapper is not Created", "", 400)
                :contract;;
    }

    public async ValueTask<IReadOnlyList<TResponse>> Read()
    {
        var spec = new CompanySpecification();
        
        var companyRepository =  _unitOfWork.Repository<Company>();

        var data = await companyRepository.GetAllAsync(spec);

        return data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() as dynamic
                : new List<TResponse>().AsReadOnly();
    }
    
    public async ValueTask<TResponse> ReadById(string contractId)
    {
        var company = await GetCompanyById(contractId);
        var data = MapperHelper.DomainToContract(company);

        return data as dynamic;

    }

    public async ValueTask Update(string contractId, TRequest contract)
    {
        var company = await GetCompanyById(contractId);
        var operations = contract as CompanyOperationsContract;
        
        company.Name = operations!.Name;
        
        var companyRepository =  _unitOfWork.Repository<Company>();

        companyRepository.Update(company);
        var result = await _unitOfWork.CompleteAsync();

        if (result != 1)
            throw new ResultException("Mapper is not Updated", "", 400);
    }

    public async ValueTask Delete(string contractId)
    {
        var company = await GetCompanyById(contractId);
        var companyRepository =  _unitOfWork.Repository<Company>();
        companyRepository.Delete(company);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result != 1)
            throw new ResultException("Mapper is not Deleted", "", 400);
    }

    private async  ValueTask<Company>  GetCompanyById(string companyId)
    {
        var spec = new SingleCompanySpecification(companyId);

     var company = await _unitOfWork.Repository<Company>().GetAsync(spec);
        
        if (company is null)
            throw new ResultException("can't get company",$"Not Found CompanyId with {companyId}",(int)HttpStatusCode.NotFound);
        
        return company;
    }
}