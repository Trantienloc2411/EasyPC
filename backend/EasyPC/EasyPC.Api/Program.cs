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
        }
        
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        
        await app.RunAsync();
    }
}