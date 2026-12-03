using System.Net;
using Microsoft.AspNetCore.HttpOverrides;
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
    // ponytail: static copy of https://www.cloudflare.com/ips/ (rarely changes).
    // If client IPs in AuditLog turn into Cloudflare IPs again, refresh this list.
    private static readonly string[] CloudflareRanges =
    [
        "173.245.48.0/20", "103.21.244.0/22", "103.22.200.0/22", "103.31.4.0/22",
        "141.101.64.0/18", "108.162.192.0/18", "190.93.240.0/20", "188.114.96.0/20",
        "197.234.240.0/22", "198.41.128.0/17", "162.158.0.0/15", "104.16.0.0/13",
        "104.24.0.0/14", "172.64.0.0/13", "131.0.72.0/22",
        "2400:cb00::/32", "2606:4700::/32", "2803:f800::/32", "2405:b500::/32",
        "2405:8100::/32", "2a06:98c0::/29", "2c0f:f248::/32",
    ];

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

        // Real client IP from X-Forwarded-For, but only when the request comes from a trusted proxy.
        // Default trust = loopback only. Add proxies via config (env vars on Render):
        //   ForwardedHeaders__KnownProxies__0  = 10.0.0.5        (single IPs)
        //   ForwardedHeaders__KnownNetworks__0 = 10.0.0.0/8      (CIDR ranges, for proxies without a fixed IP)
        // Never trust 0.0.0.0/0 or clear these lists: then any client can spoof its IP in audit logs.
        builder.Services.Configure<ForwardedHeadersOptions>(o =>
        {
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            // Render chains several internal proxies ("client, 10.x, 10.y"). Default limit 1 only
            // peels one hop and lands on another 10.x. No limit = keep peeling while the hop is
            // trusted, stop at the first untrusted IP (the real client). Still spoof-safe.
            o.ForwardLimit = null;
            foreach (var ip in builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
                o.KnownProxies.Add(IPAddress.Parse(ip));
            foreach (var cidr in builder.Configuration.GetSection("ForwardedHeaders:KnownNetworks").Get<string[]>() ?? [])
                o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(cidr));
            // Render sits behind Cloudflare: client -> Cloudflare -> Render 10.x -> app.
            if (builder.Configuration.GetValue<bool>("ForwardedHeaders:TrustCloudflare"))
                foreach (var cidr in CloudflareRanges)
                    o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(cidr));
        });

        var app = builder.Build();

        app.UseForwardedHeaders(); // must run first, before anything reads the IP or scheme

        // Configure the HTTP request pipeline.
        app.MapDefaultEndpoints();
        // Migrate in every environment so a fresh database (e.g. Render) gets its tables.
        // ponytail: migrate-on-startup assumes one instance; with several replicas, run
        // `dotnet ef database update` (or a migration bundle) as a deployment step instead.
        using (var scope = app.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<AuthorizationDbContext>().Database.MigrateAsync();
            await SeedAdminAsync(scope.ServiceProvider, app.Configuration, app.Logger);
        }

        if (app.Environment.IsDevelopment())
            app.MapOpenApi();
        
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        
        await app.RunAsync();
    }

    // Runs in any environment, but only when Seed:Admin:* is configured. Credentials come from
    // config, never from code. In production: set the vars, deploy once, then remove them.
    private static async Task SeedAdminAsync(IServiceProvider sp, IConfiguration config, ILogger logger)
    {
        var section = config.GetSection("Seed:Admin");
        var userName = section["UserName"];
        var password = section["Password"];
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("Seed:Admin not configured; skipping admin seed.");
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