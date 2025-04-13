namespace Core.Interfaces.Services;

public interface IReadGenericServices <TRequest,TResponse> :IGenericServices<TRequest,TResponse>
{
    ValueTask<IReadOnlyList<TResponse>> ReadByParentId(Guid parentContractId);
    ValueTask<TResponse> ReadSingleByParentId(Guid contractId, Guid parentContractId);
    ValueTask UpdateParentId(Guid contractId,Guid parentContractId);
}