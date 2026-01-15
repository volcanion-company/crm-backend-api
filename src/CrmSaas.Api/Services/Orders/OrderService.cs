using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;

namespace CrmSaas.Api.Services.Orders;

public interface IOrderService
{
    Task<PagedResult<Order>> GetAllAsync(Guid tenantId, int page, int pageSize, OrderType? type, OrderStatus? status);
    Task<Order?> GetByIdAsync(Guid id);
    Task<Order> CreateAsync(Order order);
    Task<Order> UpdateAsync(Order order);
    Task DeleteAsync(Guid id);
    Task<Contract> CreateContractFromOrderAsync(Guid orderId, Contract contract);
}

public class OrderService : IOrderService
{
    private readonly CrmDbContext _context;

    public OrderService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Order>> GetAllAsync(Guid tenantId, int page, int pageSize, OrderType? type, OrderStatus? status)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Where(o => o.TenantId == tenantId);

        if (type.HasValue)
        {
            query = query.Where(o => o.Type == type.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Order>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Contract)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        order.OrderNumber = await GenerateOrderNumberAsync(order.TenantId, order.Type);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task DeleteAsync(Guid id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Contract> CreateContractFromOrderAsync(Guid orderId, Contract contract)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
        {
            throw new InvalidOperationException("Order not found");
        }

        contract.OrderId = orderId;
        contract.CustomerId = order.CustomerId;
        contract.TotalValue = order.TotalAmount;
        contract.ContractNumber = await GenerateContractNumberAsync(contract.TenantId);

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();
        return contract;
    }

    private async Task<string> GenerateOrderNumberAsync(Guid tenantId, OrderType type)
    {
        var prefix = type switch
        {
            OrderType.Quotation => "QT",
            OrderType.Order => "OR",
            OrderType.Invoice => "INV",
            _ => "OR"
        };

        var count = await _context.Orders.CountAsync(o => o.TenantId == tenantId && o.Type == type);
        return $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D5}";
    }

    private async Task<string> GenerateContractNumberAsync(Guid tenantId)
    {
        var count = await _context.Contracts.CountAsync(c => c.TenantId == tenantId);
        return $"CT-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D5}";
    }
}
