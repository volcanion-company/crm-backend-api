namespace CrmSaas.Api.Models;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public string? ConnectionString { get; set; }
    public bool IsActive { get; set; }
    public string? Settings { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }
    
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public virtual ICollection<Lead> Leads { get; set; } = new List<Lead>();
}
