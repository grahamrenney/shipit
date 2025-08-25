using ShipIt.model;
using ShipIt.repository;

namespace ShipIt.service;

public class OrderService
{
    private readonly ICustomerRepository _customerRepo;
    private readonly IOrderRepository _orderRepo;

    public Order CreateOrder(string customerEmail, List<OrderItem> items)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerEmail = customerEmail,
            OrderItems = items,
            Status = OrderStatus.Pending
        };

        // --- Problem 1: Logic is scattered ---
        // Calculate the initial total price
        decimal total = 0;
        foreach (var item in items)
        {
            total += item.UnitPrice * item.Quantity;
        }
        order.TotalPrice = total;

        // --- Problem 2: The service is becoming bloated ---
        // NEW: Apply VIP Discount Logic
        var customer = _customerRepo.GetByEmail(customerEmail);
        if (customer.IsVip && order.TotalPrice > 200)
        {
            // The service directly manipulates the Order's data
            order.TotalPrice *= 0.90m;
            Console.WriteLine("Applied 10% VIP discount!");
        }

        _orderRepo.Save(order);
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