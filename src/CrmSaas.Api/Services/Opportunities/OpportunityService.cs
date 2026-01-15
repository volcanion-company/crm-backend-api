using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Opportunities;

public interface IOpportunityService
{
    Task<PagedResult<Opportunity>> GetAllAsync(Guid tenantId, int page, int pageSize, string? search, OpportunityStage? stage);
    Task<Opportunity?> GetByIdAsync(Guid id);
    Task<Opportunity> CreateAsync(Opportunity opportunity);
    Task<Opportunity> UpdateAsync(Opportunity opportunity);
    Task DeleteAsync(Guid id);
    Task<decimal> GetForecastRevenueAsync(Guid tenantId);
}

public class OpportunityService : IOpportunityService
{
    private readonly CrmDbContext _context;

    public OpportunityService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Opportunity>> GetAllAsync(Guid tenantId, int page, int pageSize, string? search, OpportunityStage? stage)
    {
        var query = _context.Opportunities
            .Include(o => o.Customer)
            .Include(o => o.AssignedToUser)
            .Where(o => o.TenantId == tenantId);

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(o => o.Name.Contains(search));
        }

        if (stage.HasValue)
        {
            query = query.Where(o => o.Stage == stage.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Opportunity>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Opportunity?> GetByIdAsync(Guid id)
    {
        return await _context.Opportunities
            .Include(o => o.Customer)
            .Include(o => o.AssignedToUser)
            .Include(o => o.OpportunityProducts)
                .ThenInclude(op => op.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Opportunity> CreateAsync(Opportunity opportunity)
    {
        _context.Opportunities.Add(opportunity);
        await _context.SaveChangesAsync();
        return opportunity;
    }

    public async Task<Opportunity> UpdateAsync(Opportunity opportunity)
    {
        _context.Opportunities.Update(opportunity);
        await _context.SaveChangesAsync();
        return opportunity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var opportunity = await _context.Opportunities.FindAsync(id);
        if (opportunity != null)
        {
            _context.Opportunities.Remove(opportunity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<decimal> GetForecastRevenueAsync(Guid tenantId)
    {
        return await _context.Opportunities
            .Where(o => o.TenantId == tenantId && 
                   o.Stage != OpportunityStage.ClosedLost && 
                   o.Stage != OpportunityStage.ClosedWon)
            .SumAsync(o => o.Amount * o.Probability / 100);
    }
}
