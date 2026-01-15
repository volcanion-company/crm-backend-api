namespace CrmSaas.Api.Models;

public enum TicketStatus
{
    New,
    Open,
    InProgress,
    Waiting,
    Resolved,
    Closed,
    Cancelled
}

public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum TicketCategory
{
    Technical,
    Billing,
    Sales,
    General,
    Other
}

public class Ticket : TenantBaseEntity
{
    public string TicketNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public TicketCategory Category { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int? SlaMinutes { get; set; }
    public DateTime? SlaBreachAt { get; set; }
    
    public virtual Customer Customer { get; set; } = null!;
    public virtual User? AssignedToUser { get; set; }
    public virtual ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}

public class TicketComment : TenantBaseEntity
{
    public Guid TicketId { get; set; }
    public string Comment { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
    
    public virtual Ticket Ticket { get; set; } = null!;
}
