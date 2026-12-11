using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using AuthorizationModule.Application.DTOs;
using AuthorizationModule.Application.Interfaces;
using AuthorizationModule.Domain.Entities;
using AuthorizationModule.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shared.Application.Common;
using Shared.Application.Interfaces;

namespace AuthorizationModule.Infrastructure.Services;

public class AuthService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    IJwtTokenGenerator jwtTokenGenerator,
    AuthorizationDbContext authorizationDbContext,
    IAuditLogger auditLogger,
    IConfiguration configuration
)
    : IAuthService
{
    
    private const string LoginFailed = "Invalid username or password";
    private const string InvalidToken = "Invalid token";
    private static readonly TimeSpan MinFailDuration = TimeSpan.FromMilliseconds(400);
    
    public async Task<Result<AuthResponseDto>> LoginAsync(string username, string password, string ipAddress,
        CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        // One normalized IP for refresh token + audit (audit column is 45 chars).
        ipAddress = NormalizeIpAddress(ipAddress);

        var user = await userManager.FindByNameAsync(username);
        if (user is null)
        {
            userManager.PasswordHasher.VerifyHashedPassword(new User(), HashDummy, password);
            await auditLogger.LogAsync(AuditActions.Login, false, username: username,
                description: "Unknown user", ipAddress: ipAddress);
            return await FailAsync(sw);
        }


        var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

        if (result.IsLockedOut)
            userManager.PasswordHasher.VerifyHashedPassword(new User(), HashDummy, password);

        var reason = result.IsLockedOut ? "Locked out"
            : !result.Succeeded ? "Wrong password"
            : !user.IsActive ? "Inactive"
            : user.IsDeleted ? "Deleted"
            : null;

        if (reason is not null)
        {
            await auditLogger.LogAsync(AuditActions.Login, false, user.Id, username,
                description: reason, ipAddress: ipAddress);
            return await FailAsync(sw);
        }

        var (response, _) =  CreateTokens(user, ipAddress);
        await authorizationDbContext.SaveChangesAsync(ct);
        await auditLogger.LogAsync(AuditActions.Login, true, user.Id, username, ipAddress: ipAddress);
        return Result<AuthResponseDto>.Success(response);
    }


    public async Task<Result<string>> RegisterAsync(string username, string email, string password)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<string>> ChangePasswordAsync(string username, string oldPassword, string newPassword)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<AuthResponseDto>> RefreshAsync(string refreshToken, string ipAddress, CancellationToken ct = default)
    {
        ipAddress = NormalizeIpAddress(ipAddress);
        var hash = HashToken(refreshToken);
    
        
        
        var stored = await authorizationDbContext.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == hash, ct);
        
        if (stored is null || stored.IsExpired || stored.IsRevoked) 
            return Result<AuthResponseDto>.Failure(InvalidToken, ErrorType.Unauthorized);
        var user = stored.User!;
        
        if(!user.IsActive || user.IsDeleted || await userManager.IsLockedOutAsync(user))
            return Result<AuthResponseDto>.Failure(InvalidToken, ErrorType.Unauthorized);
        
        var (response, newHash) = CreateTokens(user, ipAddress);
        
        stored.RevokedAt = DateTime.UtcNow;
        stored.RevokedByIp = ipAddress;
        stored.ReplacedByToken = newHash;
        
        await authorizationDbContext.SaveChangesAsync(ct);
        return Result<AuthResponseDto>.Success(response);
    }

    public async Task LogoutAsync(string refreshToken, string ipAddress, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    private (AuthResponseDto Response, string TokenHash) CreateTokens(
        User user, string ipAddress
    )
    {
        var refreshDays = int.TryParse(configuration["Jwt:RefreshDays"], out var d) && d > 0 ? d : 7;
        var accessToken = jwtTokenGenerator.GenerateJwtToken(user, out var accessExpiresAt);
        var refreshToken = jwtTokenGenerator.GenerateRefreshToken();
        var tokenHash = HashToken(refreshToken);
        var refreshExpiresAt = DateTime.UtcNow.AddDays(refreshDays);

        authorizationDbContext.RefreshTokens.Add(
            new RefreshToken
            {
                UserId = user.Id,
                Token = tokenHash,
                ExpireAt = refreshExpiresAt,
                CreatedByIp = ipAddress,
            }
        );

        return (new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpirationAt = accessExpiresAt,
            Role = user.Role.ToString(),
            UserName = user.UserName!,
        }, tokenHash);
    }

    // Every failed login takes at least MinFailDuration, so response time
    // doesn't reveal whether the username exists (lockout counter write, etc.).
    // ponytail: fixed floor; if a DB hiccup exceeds it the leak returns for that request.
    private static async Task<Result<AuthResponseDto>> FailAsync(Stopwatch sw)
    {
        var remaining = MinFailDuration - sw.Elapsed;
        if (remaining > TimeSpan.Zero) await Task.Delay(remaining);
        return Result<AuthResponseDto>.Failure(LoginFailed, ErrorType.Unauthorized);
    }

    private static string NormalizeIpAddress(string? ipAddress)
    {
        return string.IsNullOrWhiteSpace(ipAddress) ? "Unknown"
            : ipAddress.Length > 45 ? ipAddress[..45] : ipAddress;
    }
    
    //use for hash token
    private static string HashToken(string token) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static readonly string HashDummy = new PasswordHasher<User>().HashPassword(new User(), "dummy");

}