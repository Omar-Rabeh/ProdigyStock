using System.Net;
using Core.Entities.IdentityCycle;
using Core.Entities.IdentityCycle.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.IdentityServices;
using Core.Interfaces.Services;
using Core.Specifications;
using Infrastructure.Data;
using Infrastructure.Data.Identity;
using Services.Mapping;
using Shared.Contracts.Identity.Address;

namespace Services.ServiceImplementations.IdentityServices.AddressServices;

public class AddressService(IUnitOfWork<AppIdentityDbContext> unitOfWork , IUserService userService) : IReadGenericServices<AddressOperationsContract ,AddressContract,int,string  >
{
    private readonly IUnitOfWork<AppIdentityDbContext> _unitOfWork  = unitOfWork;
    private readonly IUserService _userService  = userService;
    
    public async ValueTask<AddressOperationsContract> Create(AddressOperationsContract contract)
    {
        var user = await _userService.GetUser(contract.UserId);
        var address = MapperHelper.ContractToDomain(contract);
        
        await _unitOfWork.Repository<Address>().AddAsync(address);

        var result = await _unitOfWork.CompleteAsync();

        
        return result == 1 ? contract :
                throw new ResultException("Cannot create address","Please try again",(int) HttpStatusCode.InternalServerError);
    }

    public async ValueTask<IReadOnlyList<AddressContract>> Read()
    {
        var addresses = await _unitOfWork.Repository<Address>().GetAllAsync(new AddressSpecifications());
        
        var addressesModel = addresses.Select(MapperHelper.DomainToContract).ToList().AsReadOnly()  ; 
        
        return addressesModel.Any() ? addressesModel : [] ;
    }

    public async ValueTask<AddressContract> ReadById(int contractId)
    {
        var address = await GetAddress( contractId);
        var contract = MapperHelper.DomainToContract(address);
        return contract;
    }

    public async ValueTask Update(int contractId, AddressOperationsContract contract)
    {
        var address = await GetAddress(contractId);
        
        MapperHelper.Update(address, contract);

        _unitOfWork.Repository<Address>().Update(address);
        
        var result = await _unitOfWork.CompleteAsync();

        if(result != 1)
            throw new ResultException("Cannot Update address","Please try again",(int) HttpStatusCode.InternalServerError);
    }

    public async ValueTask Delete(int contractId)
    {
        var address = await GetAddress(contractId);
        
        _unitOfWork.Repository<Address>().Delete(address);
         
        var result = await _unitOfWork.CompleteAsync();
         
        if(result != 1)
            throw new ResultException("Cannot delete address","Please try again",(int) HttpStatusCode.InternalServerError);
    }


    public async ValueTask<Address> GetAddress( int addressId)
    {
        var address = await _unitOfWork.Repository<Address>().GetAsync(new AddressSpecifications(addressId)) ??
                      throw new ResultException("can't find address",$"Please Check AddressId: {addressId}",(int) HttpStatusCode.NotFound);

        return address;
    }


    public async ValueTask<IReadOnlyList<AddressContract>> ReadByParentId(string parentContractId)
    {
        var addresses = await _unitOfWork.Repository<Address>().GetAllAsync(new AddressSpecifications(a => a.UserId == parentContractId)) ??
                      throw new ResultException("can't find address",$"Please Check UserId: {parentContractId}",(int) HttpStatusCode.NotFound);
        
        var addressesContract = addresses.Select(MapperHelper.DomainToContract).ToList().AsReadOnly();
        
        return addressesContract.Any() ? addressesContract: [] ;
    }

    public async ValueTask<AddressContract> ReadSingleByParentId(int contractId, string parentContractId)
    {
        var address = await _unitOfWork.Repository<Address>().GetAsync(new AddressSpecifications(a => ( a.UserId == parentContractId) && (a.Id == contractId) )) ??
                      throw new ResultException("can't find address",$"Please Check your Parms UserId: {parentContractId} and AddressId: {contractId}",(int) HttpStatusCode.NotFound);

        var addressContract = MapperHelper.DomainToContract(address);
        return addressContract;
    }

    public async ValueTask UpdateParentId(int contractId, string newParentContractId)
    {
        var repository =  _unitOfWork.Repository<Address>();
        var address    = await repository.GetAsync(new AddressSpecifications(contractId) ) ??
                     throw new ResultException( "can't find address",$"Please Check  AddressId: {contractId}",(int) HttpStatusCode.NotFound);
        
        var user = await _userService.GetUser(newParentContractId) ??
                    throw new ResultException("can't find User",$"Please Check  UserId: {newParentContractId}",(int) HttpStatusCode.NotFound);

        address.UserId = user.UserId;
        
        repository.Update(address);
        var result = await _unitOfWork.CompleteAsync();
        
        if(result != 1)
            throw new ResultException("Cannot Update address","Please try again",(int) HttpStatusCode.InternalServerError);
        

    }
}