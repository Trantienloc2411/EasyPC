using AuthorizationModule.Domain.Entities;
using AuthorizationModule.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using AuthorizationModule.Infrastructure;
using AuthorizationModule.Infrastructure.Data;
using EasyPC.ServiceDefaults;
using Microsoft.EntityFrameworkCore;

namespace EasyPC.Api;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();
        builder.AddServiceDefaults();
        builder.AddNpgsqlDbContext<AuthorizationDbContext>("easypcdb");
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddAuthorizationModule(builder.Configuration);
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        
       
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.MapDefaultEndpoints();
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            using var scope = app.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AuthorizationDbContext>().Database.MigrateAsync();
            await SeedAdminAsync(scope.ServiceProvider, app.Configuration, app.Logger);
        }
        
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        
        await app.RunAsync();
    }

    // Development only. Credentials come from config (Seed:Admin:*), never from code.
    private static async Task SeedAdminAsync(IServiceProvider sp, IConfiguration config, ILogger logger)
    {
        var section = config.GetSection("Seed:Admin");
        var userName = section["UserName"];
        var password = section["Password"];
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:Admin not configured; skipping admin seed.");
            return;
        }

        var userManager = sp.GetRequiredService<UserManager<User>>();
        if (await userManager.FindByNameAsync(userName) is not null) return;

        var result = await userManager.CreateAsync(new User
        {
            UserName = userName,
            Email = section["Email"] ?? $"{userName}@easypc.local",
            EmailConfirmed = true,
            Role = UserRole.Administrator,
            DateOfBirth = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        }, password);

        if (result.Succeeded)
            logger.LogInformation("Seeded admin user {UserName}.", userName);
        else
            logger.LogError("Admin seed failed: {Errors}",
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}