using System.Text;
using AuthorizationModule.Application.Commands.Login;
using AuthorizationModule.Application.Interfaces;
using AuthorizationModule.Domain.Entities;
using AuthorizationModule.Infrastructure.Data;
using AuthorizationModule.Infrastructure.Security;
using AuthorizationModule.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared.Application.Interfaces;

namespace AuthorizationModule.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthorizationModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        //Properties for UserIdentity entity
        services.AddIdentityCore<User>(o =>
            {
                o.Password.RequiredLength = 12;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequireUppercase = false;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AuthorizationDbContext>()
            .AddSignInManager();
        // Fail at startup, not at first login.
        string RequireJwt(string name) => configuration[$"Jwt:{name}"] is { Length: > 0 } v
            ? v
            : throw new InvalidOperationException($"Missing configuration 'Jwt:{name}'.");

        var issuer = RequireJwt("Issuer");
        var audience = RequireJwt("Audience");
        var keyBytes = Encoding.UTF8.GetBytes(RequireJwt("Key"));
        if (keyBytes.Length < 32)
            throw new InvalidOperationException("'Jwt:Key' must be at least 32 bytes for HS256.");

        //Register Authentication
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o => o.TokenValidationParameters = new()
            {
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                ClockSkew = TimeSpan.FromSeconds(30),
            });

        //Register DI for class.
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditLogger, AuditLoggerAdapter>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddMediatR(cfg =>
        {
            cfg.LicenseKey = configuration["LicenseKey:MediaR"];
            cfg.RegisterServicesFromAssemblyContaining<LoginCommand>();
        });

        services.AddValidatorsFromAssemblyContaining<LoginCommandValidator>();

        return services;
    }
}