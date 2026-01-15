using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Opportunities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class OpportunitiesController : ControllerBase
{
    private readonly IOpportunityService _opportunityService;

    public OpportunitiesController(IOpportunityService opportunityService)
    {
        _opportunityService = opportunityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] OpportunityStage? stage = null)
    {
        var tenantId = GetTenantId();
        var result = await _opportunityService.GetAllAsync(tenantId, page, pageSize, search, stage);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var opportunity = await _opportunityService.GetByIdAsync(id);
        if (opportunity == null)
        {
            return NotFound();
        }
        return Ok(opportunity);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Opportunity opportunity)
    {
        opportunity.TenantId = GetTenantId();
        var created = await _opportunityService.CreateAsync(opportunity);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Opportunity opportunity)
    {
        opportunity.Id = id;
        opportunity.TenantId = GetTenantId();
        var updated = await _opportunityService.UpdateAsync(opportunity);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _opportunityService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> GetForecast()
    {
        var tenantId = GetTenantId();
        var forecast = await _opportunityService.GetForecastRevenueAsync(tenantId);
        return Ok(new { forecastRevenue = forecast });
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
