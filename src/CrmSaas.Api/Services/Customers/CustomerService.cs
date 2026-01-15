using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Customers;

public interface ICustomerService
{
    Task<PagedResult<Customer>> GetAllAsync(Guid tenantId, int page, int pageSize, string? search);
    Task<Customer?> GetByIdAsync(Guid id);
    Task<Customer> CreateAsync(Customer customer);
    Task<Customer> UpdateAsync(Customer customer);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Interaction>> GetInteractionsAsync(Guid customerId);
    Task<Interaction> AddInteractionAsync(Interaction interaction);
}

public class CustomerService : ICustomerService
{
    private readonly CrmDbContext _context;

    public CustomerService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Customer>> GetAllAsync(Guid tenantId, int page, int pageSize, string? search)
    {
        var query = _context.Customers
            .Include(c => c.AssignedToUser)
            .Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(c => 
                c.Email.Contains(search) ||
                (c.FirstName != null && c.FirstName.Contains(search)) ||
                (c.LastName != null && c.LastName.Contains(search)) ||
                (c.CompanyName != null && c.CompanyName.Contains(search)));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Customer>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _context.Customers
            .Include(c => c.AssignedToUser)
            .Include(c => c.ContactPersons)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Interaction>> GetInteractionsAsync(Guid customerId)
    {
        return await _context.Interactions
            .Include(i => i.ContactedByUser)
            .Where(i => i.CustomerId == customerId)
            .OrderByDescending(i => i.InteractionDate)
            .ToListAsync();
    }

    public async Task<Interaction> AddInteractionAsync(Interaction interaction)
    {
        _context.Interactions.Add(interaction);
        await _context.SaveChangesAsync();
        return interaction;
    }
}
