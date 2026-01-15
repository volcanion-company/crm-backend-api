namespace CrmSaas.Api.Models;

public enum AuditAction
{
    Create,
    Update,
    Delete,
    Login,
    Logout,
    Export,
    Import,
    Other
}

public class AuditLog : BaseEntity
{
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    public virtual Tenant Tenant { get; set; } = null!;
    public virtual User? User { get; set; }
}
