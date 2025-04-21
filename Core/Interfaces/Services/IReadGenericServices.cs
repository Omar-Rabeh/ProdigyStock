namespace Core.Interfaces.Services;

public interface IReadGenericServices <TRequest,TResponse,TKey,TParentKey> :IGenericServices<TRequest,TResponse,TKey>
{
    ValueTask<IReadOnlyList<TResponse>> ReadByParentId(TParentKey parentContractId);
    ValueTask<TResponse> ReadSingleByParentId(TKey contractId, TParentKey parentContractId);
    ValueTask UpdateParentId(TKey contractId,TParentKey parentContractId);
}