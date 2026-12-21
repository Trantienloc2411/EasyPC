using AuthorizationModule.Application.DTOs;
using Shared.Application.Common;

namespace AuthorizationModule.Application.Interfaces;

public interface IAuthService
{
     Task<Result<AuthResponseDto>> LoginAsync(string username, string password, string ipAddress, CancellationToken ct = default);
     Task<Result<string>> RegisterAsync(string username, string email, string password);
     Task<Result<string>> ChangePasswordAsync(string username, string oldPassword, string newPassword);
     Task<Result<AuthResponseDto>> RefreshAsync(string refreshToken, string ipAddress, CancellationToken ct = default);
     Task LogoutAsync(string refreshToken, string ipAddress, CancellationToken ct = default);
     
}    