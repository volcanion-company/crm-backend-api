using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskStatus = CrmSaas.Api.Models.TaskStatus;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] TaskStatus? status = null, [FromQuery] Guid? assignedToUserId = null)
    {
        var tenantId = GetTenantId();
        var result = await _taskService.GetAllAsync(tenantId, page, pageSize, status, assignedToUserId);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskActivity task)
    {
        task.TenantId = GetTenantId();
        var created = await _taskService.CreateAsync(task);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] TaskActivity task)
    {
        task.Id = id;
        task.TenantId = GetTenantId();
        var updated = await _taskService.UpdateAsync(task);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _taskService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("reminders")]
    public async Task<IActionResult> GetUpcomingReminders()
    {
        var tenantId = GetTenantId();
        var reminders = await _taskService.GetUpcomingRemindersAsync(tenantId);
        return Ok(reminders);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
