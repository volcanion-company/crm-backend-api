using System.Security.Claims;
using CrmSaas.Api.Services;
using CrmSaas.Api.Services.Reports;

namespace CrmSaas.Api.Middleware;

public class AuditMiddleware
{
    private readonly RequestDelegate _next;

    public AuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuditService auditService)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            context.Items["UserId"] = userId;
        }

        await _next(context);

        if (context.Request.Method != "GET" && context.Response.StatusCode < 400)
        {
            var tenantId = context.Items["TenantId"] as Guid?;
            if (tenantId.HasValue && userId != Guid.Empty)
            {
                await auditService.LogAsync(
                    tenantId.Value,
                    userId,
                    context.Request.Method,
                    context.Request.Path,
                    context.Connection.RemoteIpAddress?.ToString(),
                    context.Request.Headers["User-Agent"].ToString()
                );
            }
        }
    }
}
