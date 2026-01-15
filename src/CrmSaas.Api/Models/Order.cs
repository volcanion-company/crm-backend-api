namespace CrmSaas.Api.Models;

public enum OrderStatus
{
    Draft,
    Pending,
    Confirmed,
    InProgress,
    Completed,
    Cancelled
}

public enum OrderType
{
    Quotation,
    Order,
    Invoice
}

public class Order : TenantBaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public OrderType Type { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public string? Terms { get; set; }
    public Guid? OpportunityId { get; set; }
    
    public virtual Customer Customer { get; set; } = null!;
    public virtual Opportunity? Opportunity { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual Contract? Contract { get; set; }
}

public class OrderItem : TenantBaseEntity
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
    public string? Description { get; set; }
    
    public virtual Order Order { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}

public enum ContractStatus
{
    Draft,
    Sent,
    Signed,
    Active,
    Expired,
    Terminated
}

public class Contract : TenantBaseEntity
{
    public string ContractNumber { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public ContractStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalValue { get; set; }
    public string? Terms { get; set; }
    public DateTime? SignedDate { get; set; }
    public string? SignedBy { get; set; }
    
    public virtual Order Order { get; set; } = null!;
    public virtual Customer Customer { get; set; } = null!;
}
