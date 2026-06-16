namespace DatabaseAssistant.Domain.Entities;

public enum OrderStatus { Pending = 1, Confirmed = 2, Shipped = 3, Delivered = 4, Cancelled = 5 }

public class Order
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    public DateTimeOffset? DeliveryDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Customer Customer { get; set; } = null!;
}
