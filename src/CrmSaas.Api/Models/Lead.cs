namespace CrmSaas.Api.Models;

public enum LeadStatus
{
    New,
    Contacted,
    Qualified,
    Unqualified,
    Converted,
    Lost
}

public enum LeadSource
{
    Website,
    Referral,
    SocialMedia,
    Advertisement,
    Event,
    Other
}

public class Lead : TenantBaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public LeadStatus Status { get; set; }
    public LeadSource Source { get; set; }
    public int Score { get; set; }
    public string? Notes { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public Guid? ConvertedToCustomerId { get; set; }
    public DateTime? ConvertedAt { get; set; }
    
    public virtual User? AssignedToUser { get; set; }
    public virtual Customer? ConvertedToCustomer { get; set; }
}
