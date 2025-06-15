using Core.Interfaces.Specifications;

namespace Core.Interfaces.Services;

public interface IGenericServices<TRequest,TResponse,Tkey>
{
    ValueTask<TRequest> Create(TRequest contract);
    ValueTask<IReadOnlyList<TResponse>> Read();
    ValueTask<TResponse> ReadById(Tkey contractId);
    ValueTask Update(Tkey contractId, TRequest contract);
    ValueTask Delete(Tkey contractId);

    
}