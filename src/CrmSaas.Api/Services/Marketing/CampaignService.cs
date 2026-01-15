using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Marketing;

public interface ICampaignService
{
    Task<PagedResult<Campaign>> GetAllAsync(Guid tenantId, int page, int pageSize, CampaignStatus? status);
    Task<Campaign?> GetByIdAsync(Guid id);
    Task<Campaign> CreateAsync(Campaign campaign);
    Task<Campaign> UpdateAsync(Campaign campaign);
    Task DeleteAsync(Guid id);
    Task<CampaignMember> AddMemberAsync(CampaignMember member);
    Task<IEnumerable<CampaignMember>> GetMembersAsync(Guid campaignId);
}

public class CampaignService : ICampaignService
{
    private readonly CrmDbContext _context;

    public CampaignService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Campaign>> GetAllAsync(Guid tenantId, int page, int pageSize, CampaignStatus? status)
    {
        var query = _context.Campaigns
            .Include(c => c.Owner)
            .Where(c => c.TenantId == tenantId);

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Campaign>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Campaign?> GetByIdAsync(Guid id)
    {
        return await _context.Campaigns
            .Include(c => c.Owner)
            .Include(c => c.CampaignMembers)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Campaign> CreateAsync(Campaign campaign)
    {
        _context.Campaigns.Add(campaign);
        await _context.SaveChangesAsync();
        return campaign;
    }

    public async Task<Campaign> UpdateAsync(Campaign campaign)
    {
        _context.Campaigns.Update(campaign);
        await _context.SaveChangesAsync();
        return campaign;
    }

    public async Task DeleteAsync(Guid id)
    {
        var campaign = await _context.Campaigns.FindAsync(id);
        if (campaign != null)
        {
            _context.Campaigns.Remove(campaign);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<CampaignMember> AddMemberAsync(CampaignMember member)
    {
        _context.CampaignMembers.Add(member);
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task<IEnumerable<CampaignMember>> GetMembersAsync(Guid campaignId)
    {
        return await _context.CampaignMembers
            .Include(cm => cm.Customer)
            .Include(cm => cm.Lead)
            .Where(cm => cm.CampaignId == campaignId)
            .ToListAsync();
    }
}
