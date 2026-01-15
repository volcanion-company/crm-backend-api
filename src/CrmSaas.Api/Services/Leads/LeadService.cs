using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Leads;

public interface ILeadService
{
    Task<PagedResult<Lead>> GetAllAsync(Guid tenantId, int page, int pageSize, string? search, LeadStatus? status);
    Task<Lead?> GetByIdAsync(Guid id);
    Task<Lead> CreateAsync(Lead lead);
    Task<Lead> UpdateAsync(Lead lead);
    Task DeleteAsync(Guid id);
    Task<Customer> ConvertToCustomerAsync(Guid leadId);
}

public class LeadService : ILeadService
{
    private readonly CrmDbContext _context;

    public LeadService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Lead>> GetAllAsync(Guid tenantId, int page, int pageSize, string? search, LeadStatus? status)
    {
        var query = _context.Leads
            .Include(l => l.AssignedToUser)
            .Where(l => l.TenantId == tenantId);

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(l => 
                l.Email.Contains(search) ||
                l.FirstName.Contains(search) ||
                l.LastName.Contains(search) ||
                (l.CompanyName != null && l.CompanyName.Contains(search)));
        }

        if (status.HasValue)
        {
            query = query.Where(l => l.Status == status.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Lead>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Lead?> GetByIdAsync(Guid id)
    {
        return await _context.Leads
            .Include(l => l.AssignedToUser)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<Lead> CreateAsync(Lead lead)
    {
        _context.Leads.Add(lead);
        await _context.SaveChangesAsync();
        return lead;
    }

    public async Task<Lead> UpdateAsync(Lead lead)
    {
        _context.Leads.Update(lead);
        await _context.SaveChangesAsync();
        return lead;
    }

    public async Task DeleteAsync(Guid id)
    {
        var lead = await _context.Leads.FindAsync(id);
        if (lead != null)
        {
            _context.Leads.Remove(lead);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Customer> ConvertToCustomerAsync(Guid leadId)
    {
        var lead = await _context.Leads.FindAsync(leadId);
        if (lead == null)
        {
            throw new InvalidOperationException("Lead not found");
        }

        if (lead.Status == LeadStatus.Converted)
        {
            throw new InvalidOperationException("Lead already converted");
        }

        var customer = new Customer
        {
            TenantId = lead.TenantId,
            Type = string.IsNullOrEmpty(lead.CompanyName) ? CustomerType.Individual : CustomerType.Company,
            FirstName = lead.FirstName,
            LastName = lead.LastName,
            CompanyName = lead.CompanyName,
            Email = lead.Email,
            PhoneNumber = lead.PhoneNumber,
            AssignedToUserId = lead.AssignedToUserId,
            Notes = lead.Notes
        };

        _context.Customers.Add(customer);

        lead.Status = LeadStatus.Converted;
        lead.ConvertedToCustomerId = customer.Id;
        lead.ConvertedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return customer;
    }
}
