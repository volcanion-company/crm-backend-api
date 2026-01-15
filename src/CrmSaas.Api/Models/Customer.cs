namespace CrmSaas.Api.Models;

public enum CustomerType
{
    Individual,
    Company
}

public class Customer : TenantBaseEntity
{
    public CustomerType Type { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? Notes { get; set; }
    public Guid? AssignedToUserId { get; set; }
    
    public virtual User? AssignedToUser { get; set; }
    public virtual ICollection<ContactPerson> ContactPersons { get; set; } = new List<ContactPerson>();
    public virtual ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    public virtual ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

public class ContactPerson : TenantBaseEntity
{
    public Guid CustomerId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Position { get; set; }
    public bool IsPrimary { get; set; }
    
    public virtual Customer Customer { get; set; } = null!;
}

public enum InteractionType
{
    Call,
    Email,
    Meeting,
    Note,
    Other
}

public class Interaction : TenantBaseEntity
{
    public Guid CustomerId { get; set; }
    public InteractionType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime InteractionDate { get; set; }
    public int? DurationMinutes { get; set; }
    public Guid? ContactedByUserId { get; set; }
    
    public virtual Customer Customer { get; set; } = null!;
    public virtual User? ContactedByUser { get; set; }
}
