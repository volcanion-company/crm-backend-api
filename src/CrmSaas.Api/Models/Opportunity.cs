namespace CrmSaas.Api.Models;

public enum OpportunityStage
{
    Prospecting,
    Qualification,
    NeedsAnalysis,
    ValueProposition,
    Negotiation,
    ClosedWon,
    ClosedLost
}

public class Opportunity : TenantBaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public OpportunityStage Stage { get; set; }
    public int Probability { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public DateTime? ActualCloseDate { get; set; }
    public string? Description { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? LostReason { get; set; }
    
    public virtual Customer Customer { get; set; } = null!;
    public virtual User? AssignedToUser { get; set; }
    public virtual ICollection<OpportunityProduct> OpportunityProducts { get; set; } = new List<OpportunityProduct>();
}

public class Product : TenantBaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
    
    public virtual ICollection<OpportunityProduct> OpportunityProducts { get; set; } = new List<OpportunityProduct>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

public class OpportunityProduct : TenantBaseEntity
{
    public Guid OpportunityId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
    
    public virtual Opportunity Opportunity { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}
