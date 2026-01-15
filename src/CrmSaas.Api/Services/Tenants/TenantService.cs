using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Tenants;

public interface ITenantService
{
    Task<Tenant?> ResolveTenantAsync(string identifier);
    Task<Tenant?> GetByIdAsync(Guid id);
    Task<Tenant> CreateAsync(Tenant tenant);
    string GetConnectionString();
}

public class TenantService : ITenantService
{
    private readonly CrmDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(CrmDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Tenant?> ResolveTenantAsync(string identifier)
    {
        return await _context.Tenants
            .Where(t => t.Subdomain == identifier || t.Id.ToString() == identifier)
            .FirstOrDefaultAsync();
    }

    public async Task<Tenant?> GetByIdAsync(Guid id)
    {
        return await _context.Tenants.FindAsync(id);
    }

    public async Task<Tenant> CreateAsync(Tenant tenant)
    {
        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync();
        return tenant;
    }

    public string GetConnectionString()
    {
        var tenant = _httpContextAccessor.HttpContext?.Items["Tenant"] as Tenant;
        
        if (tenant?.ConnectionString != null)
        {
            return tenant.ConnectionString;
        }

        return _configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string not configured");
    }
}
