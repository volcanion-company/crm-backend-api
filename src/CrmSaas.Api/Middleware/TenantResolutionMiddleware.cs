using CrmSaas.Api.Data;
using CrmSaas.Api.Services;
using CrmSaas.Api.Services.Tenants;

namespace CrmSaas.Api.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;

    public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService, CrmDbContext dbContext)
    {
        var tenantIdentifier = context.Request.Headers["X-Tenant-ID"].FirstOrDefault()
            ?? context.Request.Host.Host.Split('.').FirstOrDefault();

        if (!string.IsNullOrEmpty(tenantIdentifier))
        {
            var tenant = await tenantService.ResolveTenantAsync(tenantIdentifier);
            if (tenant != null)
            {
                context.Items["TenantId"] = tenant.Id;
                context.Items["Tenant"] = tenant;
                dbContext.SetTenantId(tenant.Id);
                _logger.LogInformation("Resolved tenant: {TenantId}", tenant.Id);
            }
            else
            {
                _logger.LogWarning("Tenant not found: {TenantIdentifier}", tenantIdentifier);
            }
        }

        await _next(context);
    }
}
