namespace ShipIt.model;

public class Order
{
    // --- Behaviour and Rules are now within the class ---

    // The constructor ensures a valid object is always created.
    public Order(string customerEmail, List<OrderItem> items)
    {
        Id = Guid.NewGuid();
        CustomerEmail = customerEmail;
        OrderItems = items;
        Status = OrderStatus.Pending;
        RecalculateTotalPrice(); // Calculate total on creation
    }

    public Guid Id { get; } // Can only be set internally
    public List<OrderItem> OrderItems { get; }
    public decimal TotalPrice { get; private set; }
    public string CustomerEmail { get; private set; }
    public OrderStatus Status { get; private set; }

    // Encapsulated behaviour
    private void RecalculateTotalPrice()
    {
        TotalPrice = OrderItems.Sum(item => item.UnitPrice * item.Quantity);
    }

    public void ApplyVipDiscount()
    {
        // The rule for the discount now lives with the Order.
        if (TotalPrice > 200)
        {
            TotalPrice *= 0.90m;
            Console.WriteLine("Applied 10% VIP discount!");
        }
    }

    public void Cancel()
    {
        // State transition logic is now self-contained.
        // This is a "Guard Clause".
        if (Status != OrderStatus.Pending) throw new InvalidOperationException("Only pending orders can be cancelled.");
        Status = OrderStatus.Cancelled;
        Console.WriteLine("Order " + Id + " cancelled.");
    }
}

public class OrderItem
{
    public string ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Cancelled
}