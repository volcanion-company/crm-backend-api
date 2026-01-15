namespace CrmSaas.Api.Models;

public enum CampaignType
{
    Email,
    SMS,
    SocialMedia,
    Event,
    Other
}

public enum CampaignStatus
{
    Draft,
    Scheduled,
    Active,
    Paused,
    Completed,
    Cancelled
}

public class Campaign : TenantBaseEntity
{
    public string Name { get; set; } = string.Empty;
    public CampaignType Type { get; set; }
    public CampaignStatus Status { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public decimal ActualCost { get; set; }
    public int TargetCount { get; set; }
    public int ReachedCount { get; set; }
    public int ResponseCount { get; set; }
    public Guid? OwnerId { get; set; }
    
    public virtual User? Owner { get; set; }
    public virtual ICollection<CampaignMember> CampaignMembers { get; set; } = new List<CampaignMember>();
}

public enum CampaignMemberStatus
{
    Sent,
    Delivered,
    Opened,
    Clicked,
    Responded,
    Bounced,
    Unsubscribed
}

public class CampaignMember : TenantBaseEntity
{
    public Guid CampaignId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public CampaignMemberStatus Status { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? OpenedAt { get; set; }
    public DateTime? ClickedAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    
    public virtual Campaign Campaign { get; set; } = null!;
    public virtual Customer? Customer { get; set; }
    public virtual Lead? Lead { get; set; }
}
