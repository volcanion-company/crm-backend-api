using CrmSaas.Api.Data;
using CrmSaas.Api.Models;
using CrmSaas.Api.Services.Reports;
using Microsoft.EntityFrameworkCore;
using TaskStatus = CrmSaas.Api.Models.TaskStatus;

namespace CrmSaas.Api.Services.Tasks;

public interface ITaskService
{
    Task<PagedResult<TaskActivity>> GetAllAsync(Guid tenantId, int page, int pageSize, TaskStatus? status, Guid? assignedToUserId);
    Task<TaskActivity?> GetByIdAsync(Guid id);
    Task<TaskActivity> CreateAsync(TaskActivity task);
    Task<TaskActivity> UpdateAsync(TaskActivity task);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<TaskActivity>> GetUpcomingRemindersAsync(Guid tenantId);
}

public class TaskService : ITaskService
{
    private readonly CrmDbContext _context;

    public TaskService(CrmDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TaskActivity>> GetAllAsync(Guid tenantId, int page, int pageSize, TaskStatus? status, Guid? assignedToUserId)
    {
        var query = _context.TaskActivities
            .Include(t => t.AssignedToUser)
            .Include(t => t.Customer)
            .Include(t => t.Lead)
            .Include(t => t.Opportunity)
            .Where(t => t.TenantId == tenantId);

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(t => t.AssignedToUserId == assignedToUserId.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(t => t.DueDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<TaskActivity>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<TaskActivity?> GetByIdAsync(Guid id)
    {
        return await _context.TaskActivities
            .Include(t => t.AssignedToUser)
            .Include(t => t.Customer)
            .Include(t => t.Lead)
            .Include(t => t.Opportunity)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TaskActivity> CreateAsync(TaskActivity task)
    {
        _context.TaskActivities.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskActivity> UpdateAsync(TaskActivity task)
    {
        _context.TaskActivities.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task DeleteAsync(Guid id)
    {
        var task = await _context.TaskActivities.FindAsync(id);
        if (task != null)
        {
            _context.TaskActivities.Remove(task);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TaskActivity>> GetUpcomingRemindersAsync(Guid tenantId)
    {
        return await _context.TaskActivities
            .Where(t => t.TenantId == tenantId &&
                   t.HasReminder &&
                   !t.ReminderSent &&
                   t.ReminderDate <= DateTime.UtcNow.AddHours(1))
            .ToListAsync();
    }
}
