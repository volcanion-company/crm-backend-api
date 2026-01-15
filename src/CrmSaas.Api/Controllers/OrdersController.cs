using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] OrderType? type = null, [FromQuery] OrderStatus? status = null)
    {
        var tenantId = GetTenantId();
        var result = await _orderService.GetAllAsync(tenantId, page, pageSize, type, status);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Order order)
    {
        order.TenantId = GetTenantId();
        var created = await _orderService.CreateAsync(order);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Order order)
    {
        order.Id = id;
        order.TenantId = GetTenantId();
        var updated = await _orderService.UpdateAsync(order);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _orderService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/contract")]
    public async Task<IActionResult> CreateContract(Guid id, [FromBody] Contract contract)
    {
        contract.TenantId = GetTenantId();
        var created = await _orderService.CreateContractFromOrderAsync(id, contract);
        return Ok(created);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
