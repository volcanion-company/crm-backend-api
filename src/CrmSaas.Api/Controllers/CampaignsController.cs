using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Marketing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class CampaignsController : ControllerBase
{
    private readonly ICampaignService _campaignService;

    public CampaignsController(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] CampaignStatus? status = null)
    {
        var tenantId = GetTenantId();
        var result = await _campaignService.GetAllAsync(tenantId, page, pageSize, status);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var campaign = await _campaignService.GetByIdAsync(id);
        if (campaign == null)
        {
            return NotFound();
        }
        return Ok(campaign);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Campaign campaign)
    {
        campaign.TenantId = GetTenantId();
        var created = await _campaignService.CreateAsync(campaign);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Campaign campaign)
    {
        campaign.Id = id;
        campaign.TenantId = GetTenantId();
        var updated = await _campaignService.UpdateAsync(campaign);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _campaignService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/members")]
    public async Task<IActionResult> GetMembers(Guid id)
    {
        var members = await _campaignService.GetMembersAsync(id);
        return Ok(members);
    }

    [HttpPost("{id}/members")]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] CampaignMember member)
    {
        member.CampaignId = id;
        member.TenantId = GetTenantId();
        var created = await _campaignService.AddMemberAsync(member);
        return Ok(created);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
