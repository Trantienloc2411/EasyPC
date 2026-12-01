using AuthorizationModule.Application.Interfaces;
using AuthorizationModule.Domain.Entities;
using AuthorizationModule.Infrastructure.Data;
using AuthorizationModule.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Common;

namespace AuthorizationModule.Infrastructure.Services;

public class AuthService 
        (
            UserManager<User> UserManager, 
            SignInManager<User> SignInManager,
            IJwtTokenGenerator JwtTokenGenerator,
            AuthorizationDbContext AuthorizationDbContext
        ) 
    : IAuthService
{
    public async Task<Result<string>> LoginAsync(string username, string password, string ipAddress)
    {
        
        var user = await UserManager.FindByNameAsync(username);
        if (user is null || !user.IsActive || user.IsDeleted)
        {
            userManager.PasswordHasher.VerifyHashedPassword(new User(), HashDummy, password);
            return Result<AuthResponseDto>.Failure("Invalid login attempt");
        }
           

        var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
            if (!result.Succeeded)
                return Result<string>.Failure("Invalid login attempt");
        
        var accessToken = JwtTokenGenerator.GenerateJwtToken(user, out var expiresAt);
        var refreshToken = JwtTokenGenerator.GenerateRefreshToken();

        AuthorizationDbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = "Hashtoken",
            ExpireAt = DateTime.UtcNow.AddDays(7),
            CreatedByIp = ipAddress,
        });
        await AuthorizationDbContext.SaveChangesAsync();
        
        return
        
        

        return Result<string>.Success("Success");
        
        // TODO: Need implement the JWT Token and Refresh Token here
    }
    

    public async Task<Result<string>> RegisterAsync(string username, string email, string password)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<string>> ChangePasswordAsync(string username, string oldPassword, string newPassword)
    {
        throw new NotImplementedException();
    }
    
    
    //use for hash token
    private static string HashToken(string token) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static readonly string HashDummy = new PasswordHasher<User>().HashPassword(new User(), "dummy");
}