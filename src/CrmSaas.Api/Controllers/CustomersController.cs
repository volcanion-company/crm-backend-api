using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
    {
        var tenantId = GetTenantId();
        var result = await _customerService.GetAllAsync(tenantId, page, pageSize, search);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer == null)
        {
            return NotFound();
        }
        return Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer customer)
    {
        customer.TenantId = GetTenantId();
        var created = await _customerService.CreateAsync(customer);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Customer customer)
    {
        customer.Id = id;
        customer.TenantId = GetTenantId();
        var updated = await _customerService.UpdateAsync(customer);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _customerService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/interactions")]
    public async Task<IActionResult> GetInteractions(Guid id)
    {
        var interactions = await _customerService.GetInteractionsAsync(id);
        return Ok(interactions);
    }

    [HttpPost("{id}/interactions")]
    public async Task<IActionResult> AddInteraction(Guid id, [FromBody] Interaction interaction)
    {
        interaction.CustomerId = id;
        interaction.TenantId = GetTenantId();
        var created = await _customerService.AddInteractionAsync(interaction);
        return Ok(created);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
