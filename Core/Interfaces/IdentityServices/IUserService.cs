using Microsoft.AspNetCore.Http;
using Shared.Contracts.Identity;

namespace Core.Interfaces.IdentityServices;

public interface IUserService
{
    Task<UserContract?> Login(LoginOperationsContract loginDto);
    Task<UserContract?> GetUser(string id);
    IReadOnlyList<UserContract> GetUsers();
    Task<UserContract> Register(RegisterOperationsContract parm);
    Task<UserContract> GetCurrentUser(string email, HttpRequest request);
    Task<bool> CheckEmailExistAsyns(string email);
    Task Edit(string userId , RegisterOperationsContract parm);
    public Task DeleteUser(string userId);
}