namespace DatabaseAssistant.Domain.Entities;

public enum CustomerStatus { Active = 1, Inactive = 2, Suspended = 3 }

public class Customer
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public CustomerStatus Status { get; set; } = CustomerStatus.Active;
    public string? Email { get; set; }
    public decimal TotalPurchaseAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
}
