using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] TicketStatus? status = null, [FromQuery] TicketPriority? priority = null)
    {
        var tenantId = GetTenantId();
        var result = await _ticketService.GetAllAsync(tenantId, page, pageSize, status, priority);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Ticket ticket)
    {
        ticket.TenantId = GetTenantId();
        var created = await _ticketService.CreateAsync(ticket);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Ticket ticket)
    {
        ticket.Id = id;
        ticket.TenantId = GetTenantId();
        var updated = await _ticketService.UpdateAsync(ticket);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _ticketService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/comments")]
    public async Task<IActionResult> GetComments(Guid id)
    {
        var comments = await _ticketService.GetCommentsAsync(id);
        return Ok(comments);
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(Guid id, [FromBody] TicketComment comment)
    {
        comment.TicketId = id;
        comment.TenantId = GetTenantId();
        var created = await _ticketService.AddCommentAsync(comment);
        return Ok(created);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
