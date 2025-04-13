namespace Core.Interfaces.Services;

public interface IGenericServices<TRequest,TResponse>
{
    ValueTask<TRequest> Create(TRequest contract);
    ValueTask<IReadOnlyList<TResponse>> Read();
    ValueTask<TResponse> ReadById(Guid contractId);
    ValueTask Update(Guid contractId, TRequest contract);
    ValueTask Delete(Guid contractId);

    
}