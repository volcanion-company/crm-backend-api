using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Leads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class LeadsController : ControllerBase
{
    private readonly ILeadService _leadService;

    public LeadsController(ILeadService leadService)
    {
        _leadService = leadService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] LeadStatus? status = null)
    {
        var tenantId = GetTenantId();
        var result = await _leadService.GetAllAsync(tenantId, page, pageSize, search, status);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var lead = await _leadService.GetByIdAsync(id);
        if (lead == null)
        {
            return NotFound();
        }
        return Ok(lead);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Lead lead)
    {
        lead.TenantId = GetTenantId();
        var created = await _leadService.CreateAsync(lead);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Lead lead)
    {
        lead.Id = id;
        lead.TenantId = GetTenantId();
        var updated = await _leadService.UpdateAsync(lead);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _leadService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/convert")]
    public async Task<IActionResult> ConvertToCustomer(Guid id)
    {
        var customer = await _leadService.ConvertToCustomerAsync(id);
        return Ok(customer);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
