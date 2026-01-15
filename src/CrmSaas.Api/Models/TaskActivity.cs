namespace CrmSaas.Api.Models;

public enum TaskStatus
{
    NotStarted,
    InProgress,
    Completed,
    Deferred,
    Cancelled
}

public enum TaskPriority
{
    Low,
    Medium,
    High
}

public enum TaskType
{
    Call,
    Email,
    Meeting,
    Todo,
    Reminder,
    Other
}

public class TaskActivity : TenantBaseEntity
{
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskType Type { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }
    public bool HasReminder { get; set; }
    public DateTime? ReminderDate { get; set; }
    public bool ReminderSent { get; set; }
    
    public virtual User? AssignedToUser { get; set; }
    public virtual Customer? Customer { get; set; }
    public virtual Lead? Lead { get; set; }
    public virtual Opportunity? Opportunity { get; set; }
}
