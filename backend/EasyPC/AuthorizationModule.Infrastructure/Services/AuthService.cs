using AuthorizationModule.Application.Interfaces;
using AuthorizationModule.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Shared.Application.Common;

namespace AuthorizationModule.Infrastructure.Services;

public class AuthService 
        (UserManager<User> UserManager, 
            SignInManager<User> SignInManager) 
    : IAuthService
{
    public async Task<Result<string>> LoginAsync(string username, string password)
    {
        var user = await UserManager.FindByNameAsync(username);
        if (user is null || !user.IsActive || user.IsDeleted)
            return Result<string>.Failure("User not found");

        var result = await SignInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
            if (!result.Succeeded)
                return Result<string>.Failure("Invalid login attempt");
        
        //create jwtToken + refreshToken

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
}