using AuthorizationModule.Application.DTOs;
using AuthorizationModule.Application.Interfaces;
using AuthorizationModule.Application.Queries.GetAuditLogs;
using AuthorizationModule.Domain.Entities;
using AuthorizationModule.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Shared.Application.Common;

namespace AuthorizationModule.Infrastructure.Services;

public class AuditLogService(AuthorizationDbContext dbContext) : IAuditLogService
{
    public async Task LogAsync(AuditLog auditLog, CancellationToken cancellationToken)
    {
        try
        {
            dbContext.AuditLogs.Add(auditLog);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch 
        {
            dbContext.Entry(auditLog).State = EntityState.Detached;
            throw;
        }
    }

    public async Task<PageResult<AuditLogDto>> GetPagedAsync(GetAuditLogsQuery query, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var logs = dbContext.AuditLogs.AsNoTracking();
        if(query.UserId is not null) logs = logs.Where(x => x.UserId == query.UserId);
        if(!string.IsNullOrWhiteSpace(query.Action)) logs = logs.Where(x => x.Action == query.Action);
        if(query.From is not null) logs = logs.Where(x => x.Timestamp >= query.From);
        if (query.To is not null) logs = logs.Where(x => x.Timestamp < query.To);

        var total = await logs.CountAsync(cancellationToken);
        var items = await logs
            .OrderByDescending(x => x.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AuditLogDto
            {
                IsSuccess =  x.IsSuccess,
                Id = x.Id,
                UserId = x.UserId,
                Username = x.UserName,
                Action = x.Action ?? "",
                HttpMethod = x.HttpMethod,
                Endpoint = x.Endpoint,
                StatusCode = x.StatusCode,
                IpAddress = x.IpAddress,
                Description = x.Description,
                Timestamp = x.Timestamp,
            })
            .ToListAsync(cancellationToken);
        return new PageResult<AuditLogDto>
        {
            Items = items,
            TotalCount = total,
            PageSize = pageSize,
            Page = page,

        };
    }
}