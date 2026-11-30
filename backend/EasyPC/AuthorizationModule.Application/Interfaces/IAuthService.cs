using Shared.Application.Common;

namespace AuthorizationModule.Application.Interfaces;

public interface IAuthService
{
     Task<Result<string>> LoginAsync(string username, string password);
     Task<Result<string>> RegisterAsync(string username, string email, string password);
     Task<Result<string>> ChangePasswordAsync(string username, string oldPassword, string newPassword);
}