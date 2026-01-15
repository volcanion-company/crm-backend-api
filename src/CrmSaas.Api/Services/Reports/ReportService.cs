using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CrmSaas.Api.Services.Reports;

public interface IReportService
{
    Task<DashboardReport> GetDashboardReportAsync(Guid tenantId);
    Task<SalesReport> GetSalesReportAsync(Guid tenantId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<dynamic>> GetCustomReportAsync(Guid tenantId, string reportType);
}

public interface IAuditService
{
    Task LogAsync(Guid tenantId, Guid userId, string action, string path, string? ipAddress, string? userAgent);
    Task LogEntityChangeAsync(Guid tenantId, Guid? userId, AuditAction action, string entityType, Guid? entityId, object? oldValues, object? newValues);
    Task<PagedResult<AuditLog>> GetAuditLogsAsync(Guid tenantId, int page, int pageSize);
}

public class ReportService : IReportService
{
    private readonly CrmDbContext _context;

    public ReportService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardReport> GetDashboardReportAsync(Guid tenantId)
    {
        var now = DateTime.UtcNow;
        var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);

        var totalCustomers = await _context.Customers.CountAsync(c => c.TenantId == tenantId);
        var newCustomersThisMonth = await _context.Customers
            .CountAsync(c => c.TenantId == tenantId && c.CreatedAt >= firstDayOfMonth);

        var totalLeads = await _context.Leads.CountAsync(l => l.TenantId == tenantId);
        var newLeadsThisMonth = await _context.Leads
            .CountAsync(l => l.TenantId == tenantId && l.CreatedAt >= firstDayOfMonth);

        var openOpportunities = await _context.Opportunities
            .Where(o => o.TenantId == tenantId && 
                   o.Stage != OpportunityStage.ClosedWon && 
                   o.Stage != OpportunityStage.ClosedLost)
            .CountAsync();

        var totalOpportunityValue = await _context.Opportunities
            .Where(o => o.TenantId == tenantId && 
                   o.Stage != OpportunityStage.ClosedWon && 
                   o.Stage != OpportunityStage.ClosedLost)
            .SumAsync(o => o.Amount);

        var wonDealsThisMonth = await _context.Opportunities
            .Where(o => o.TenantId == tenantId && 
                   o.Stage == OpportunityStage.ClosedWon &&
                   o.ActualCloseDate >= firstDayOfMonth)
            .SumAsync(o => o.Amount);

        var openTickets = await _context.Tickets
            .CountAsync(t => t.TenantId == tenantId && 
                        t.Status != TicketStatus.Closed && 
                        t.Status != TicketStatus.Resolved);

        return new DashboardReport
        {
            TotalCustomers = totalCustomers,
            NewCustomersThisMonth = newCustomersThisMonth,
            TotalLeads = totalLeads,
            NewLeadsThisMonth = newLeadsThisMonth,
            OpenOpportunities = openOpportunities,
            TotalOpportunityValue = totalOpportunityValue,
            WonDealsThisMonth = wonDealsThisMonth,
            OpenTickets = openTickets
        };
    }

    public async Task<SalesReport> GetSalesReportAsync(Guid tenantId, DateTime startDate, DateTime endDate)
    {
        var wonDeals = await _context.Opportunities
            .Where(o => o.TenantId == tenantId &&
                   o.Stage == OpportunityStage.ClosedWon &&
                   o.ActualCloseDate >= startDate &&
                   o.ActualCloseDate <= endDate)
            .ToListAsync();

        var totalRevenue = wonDeals.Sum(o => o.Amount);
        var dealCount = wonDeals.Count;

        var topSalespeople = await _context.Opportunities
            .Where(o => o.TenantId == tenantId &&
                   o.Stage == OpportunityStage.ClosedWon &&
                   o.ActualCloseDate >= startDate &&
                   o.ActualCloseDate <= endDate &&
                   o.AssignedToUserId != null)
            .GroupBy(o => new { o.AssignedToUserId, o.AssignedToUser!.FirstName, o.AssignedToUser.LastName })
            .Select(g => new SalesPersonReport
            {
                UserId = g.Key.AssignedToUserId!.Value,
                Name = $"{g.Key.FirstName} {g.Key.LastName}",
                TotalRevenue = g.Sum(o => o.Amount),
                DealCount = g.Count()
            })
            .OrderByDescending(s => s.TotalRevenue)
            .Take(10)
            .ToListAsync();

        return new SalesReport
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalRevenue = totalRevenue,
            DealCount = dealCount,
            AverageDealSize = dealCount > 0 ? totalRevenue / dealCount : 0,
            TopSalespeople = topSalespeople
        };
    }

    public async Task<IEnumerable<dynamic>> GetCustomReportAsync(Guid tenantId, string reportType)
    {
        return reportType.ToLower() switch
        {
            "leadsbysource" => await GetLeadsBySourceAsync(tenantId),
            "opportunitiesbystage" => await GetOpportunitiesByStageAsync(tenantId),
            "ticketsbystatus" => await GetTicketsByStatusAsync(tenantId),
            _ => throw new ArgumentException("Invalid report type")
        };
    }

    private async Task<IEnumerable<dynamic>> GetLeadsBySourceAsync(Guid tenantId)
    {
        return await _context.Leads
            .Where(l => l.TenantId == tenantId)
            .GroupBy(l => l.Source)
            .Select(g => new { Source = g.Key.ToString(), Count = g.Count() })
            .ToListAsync<dynamic>();
    }

    private async Task<IEnumerable<dynamic>> GetOpportunitiesByStageAsync(Guid tenantId)
    {
        return await _context.Opportunities
            .Where(o => o.TenantId == tenantId)
            .GroupBy(o => o.Stage)
            .Select(g => new { Stage = g.Key.ToString(), Count = g.Count(), TotalValue = g.Sum(o => o.Amount) })
            .ToListAsync<dynamic>();
    }

    private async Task<IEnumerable<dynamic>> GetTicketsByStatusAsync(Guid tenantId)
    {
        return await _context.Tickets
            .Where(t => t.TenantId == tenantId)
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
            .ToListAsync<dynamic>();
    }
}

public class AuditService : IAuditService
{
    private readonly CrmDbContext _context;

    public AuditService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(Guid tenantId, Guid userId, string action, string path, string? ipAddress, string? userAgent)
    {
        var auditLog = new AuditLog
        {
            TenantId = tenantId,
            UserId = userId,
            Action = AuditAction.Other,
            EntityType = path,
            IpAddress = ipAddress,
            UserAgent = userAgent
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task LogEntityChangeAsync(Guid tenantId, Guid? userId, AuditAction action, string entityType, Guid? entityId, object? oldValues, object? newValues)
    {
        var auditLog = new AuditLog
        {
            TenantId = tenantId,
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
            NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task<PagedResult<AuditLog>> GetAuditLogsAsync(Guid tenantId, int page, int pageSize)
    {
        var query = _context.AuditLogs
            .Include(al => al.User)
            .Where(al => al.TenantId == tenantId);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(al => al.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<AuditLog>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }
}

public class DashboardReport
{
    public int TotalCustomers { get; set; }
    public int NewCustomersThisMonth { get; set; }
    public int TotalLeads { get; set; }
    public int NewLeadsThisMonth { get; set; }
    public int OpenOpportunities { get; set; }
    public decimal TotalOpportunityValue { get; set; }
    public decimal WonDealsThisMonth { get; set; }
    public int OpenTickets { get; set; }
}

public class SalesReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalRevenue { get; set; }
    public int DealCount { get; set; }
    public decimal AverageDealSize { get; set; }
    public IEnumerable<SalesPersonReport> TopSalespeople { get; set; } = new List<SalesPersonReport>();
}

public class SalesPersonReport
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public int DealCount { get; set; }
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
