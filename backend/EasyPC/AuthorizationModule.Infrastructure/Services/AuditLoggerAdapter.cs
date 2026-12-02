using AuthorizationModule.Application.Interfaces;
using AuthorizationModule.Domain.Entities;
using Microsoft.Extensions.Logging;
using Shared.Application.Interfaces;

namespace AuthorizationModule.Infrastructure.Services;

public class AuditLoggerAdapter(IAuditLogService auditLogService, ILogger<AuditLoggerAdapter> logger) : IAuditLogger
{
    public async Task LogAsync(
        string action,
        bool isSuccess,
        Guid? userId = null,
        string? username = null,
        string? description = null,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await auditLogService.LogAsync(new AuditLog
            {
                Action = action,
                IsSuccess = isSuccess,
                UserId = userId,
                UserName = username?.Length > 100
                    ? username[..100]
                    : username, //in-case some exploit bugs happen, they couldn't exceed 100 chars
                Description = description,
                Timestamp = DateTime.UtcNow,
                IpAddress = ipAddress
            }, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Audit write cancelled: {action} for {username}", action, username);
        }
        catch (Exception e)
        {
            logger.LogError(e, "An error occurred while logging in {action}", action);
        }
    }
        
}