using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Tickets;

public interface ITicketService
{
    Task<PagedResult<Ticket>> GetAllAsync(Guid tenantId, int page, int pageSize, TicketStatus? status, TicketPriority? priority);
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<Ticket> CreateAsync(Ticket ticket);
    Task<Ticket> UpdateAsync(Ticket ticket);
    Task DeleteAsync(Guid id);
    Task<TicketComment> AddCommentAsync(TicketComment comment);
    Task<IEnumerable<TicketComment>> GetCommentsAsync(Guid ticketId);
}

public class TicketService : ITicketService
{
    private readonly CrmDbContext _context;

    public TicketService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Ticket>> GetAllAsync(Guid tenantId, int page, int pageSize, TicketStatus? status, TicketPriority? priority)
    {
        var query = _context.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedToUser)
            .Where(t => t.TenantId == tenantId);

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Ticket>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        return await _context.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedToUser)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        ticket.TicketNumber = await GenerateTicketNumberAsync(ticket.TenantId);
        
        if (ticket.Priority == TicketPriority.Critical)
        {
            ticket.SlaMinutes = 60;
            ticket.SlaBreachAt = DateTime.UtcNow.AddMinutes(60);
        }
        else if (ticket.Priority == TicketPriority.High)
        {
            ticket.SlaMinutes = 240;
            ticket.SlaBreachAt = DateTime.UtcNow.AddMinutes(240);
        }

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<Ticket> UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task DeleteAsync(Guid id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket != null)
        {
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<TicketComment> AddCommentAsync(TicketComment comment)
    {
        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<IEnumerable<TicketComment>> GetCommentsAsync(Guid ticketId)
    {
        return await _context.TicketComments
            .Where(tc => tc.TicketId == ticketId)
            .OrderBy(tc => tc.CreatedAt)
            .ToListAsync();
    }

    private async Task<string> GenerateTicketNumberAsync(Guid tenantId)
    {
        var count = await _context.Tickets.CountAsync(t => t.TenantId == tenantId);
        return $"TK-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D5}";
    }
}
