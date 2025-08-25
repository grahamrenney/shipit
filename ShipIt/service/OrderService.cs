using ShipIt.model;

namespace ShipIt.service;

public class OrderService
{
    public Order CreateOrder(string customerEmail, List<OrderItem> items)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerEmail = customerEmail,
            OrderItems = items,
            Status = OrderStatus.Pending
        };

        // Calculate the total price
        decimal total = 0;
        foreach (var item in items)
        {
            total += item.UnitPrice * item.Quantity;
        }
        order.TotalPrice = total;

        // Save to database...
        Console.WriteLine("Saving order " + order.Id);
        return order;
    }

    public void CancelOrder(Order order)
    {
        // Business rule: Can only cancel pending orders.
        if (order.Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("Only pending orders can be cancelled.");
        }
        order.Status = OrderStatus.Cancelled;
        
        // Update database...
        Console.WriteLine("Order " + order.Id + " cancelled.");
    }
}