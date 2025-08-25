namespace ShipIt.Tests;

using ShipIt.model;
using ShipIt.service;

public class OrderServiceTests
{
    [Fact]
    public void CreateOrder_SetsTotalAndStatus()
    {
        // Arrange
        var service = new OrderService();
        var items = new List<OrderItem>
        {
            new OrderItem { ProductId = "A", Quantity = 2, UnitPrice = 10 },
            new OrderItem { ProductId = "B", Quantity = 1, UnitPrice = 5 }
        };
        string email = "test@example.com";

        // Act
        var order = service.CreateOrder(email, items);

        // Assert
        Assert.Equal(25, order.TotalPrice);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(email, order.CustomerEmail);
        Assert.Equal(2, order.OrderItems.Count);
    }

    [Fact]
    public void CancelOrder_PendingOrder_SetsStatusToCancelled()
    {
        // Arrange
        var service = new OrderService();
        var order = new Order { Status = OrderStatus.Pending };

        // Act
        service.CancelOrder(order);

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void CancelOrder_NonPendingOrder_ThrowsException()
    {
        // Arrange
        var service = new OrderService();
        var order = new Order { Status = OrderStatus.Paid };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => service.CancelOrder(order));
    }
}