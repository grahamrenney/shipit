using Moq;
using ShipIt.model;
using ShipIt.repository;
using ShipIt.service;

public class OrderServiceTests
{
    private readonly Mock<ICustomerRepository> customerRepo;
    private readonly Mock<IOrderRepository> orderRepo;
    private readonly OrderService service;

    public OrderServiceTests()
    {
        customerRepo = new Mock<ICustomerRepository>();
        orderRepo = new Mock<IOrderRepository>();
        service = new OrderService(customerRepo.Object, orderRepo.Object);
    }

    [Fact]
    public void CreateOrder_AppliesVipDiscount_WhenCustomerIsVip()
    {
        customerRepo.Setup(r => r.GetByEmail(It.IsAny<string>())).Returns(new Customer { IsVip = true });
        orderRepo.Setup(r => r.Save(It.IsAny<Order>()));

        var order = service.CreateOrder(
            "alice.vip@example.com",
            new List<OrderItem>
            {
                new() { UnitPrice = 150, Quantity = 2 },
                new() { UnitPrice = 50, Quantity = 1 }
            });

        Assert.Equal(0.9m * 350, order.TotalPrice);
    }

    [Fact]
    public void CreateOrder_DoesNotApplyVipDiscount_WhenCustomerIsNotVip()
    {
        customerRepo.Setup(r => r.GetByEmail(It.IsAny<string>())).Returns(new Customer { IsVip = false });
        orderRepo.Setup(r => r.Save(It.IsAny<Order>()));

        var order = service.CreateOrder(
            "bob@example.com",
            new List<OrderItem>
            {
                new() { UnitPrice = 150, Quantity = 2 },
                new() { UnitPrice = 50, Quantity = 1 }
            });

        Assert.Equal(350, order.TotalPrice);
    }

    [Fact]
    public void CancelOrder_ChangesStatusToCancelled()
    {
        var order = new Order(
            "bob@example.com",
            new List<OrderItem>
            {
                new() { UnitPrice = 100, Quantity = 1 }
            });
        orderRepo.Setup(r => r.GetById(order.Id)).Returns(order);
        orderRepo.Setup(r => r.Save(It.IsAny<Order>()));

        service.CancelOrder(order.Id);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void CancelOrder_Throws_WhenOrderNotPending()
    {
        var order = new Order(
            "bob@example.com",
            new List<OrderItem>
            {
                new() { UnitPrice = 100, Quantity = 1 }
            });

        order.Cancel(); // Cancel once

        orderRepo.Setup(r => r.GetById(order.Id)).Returns(order);
        orderRepo.Setup(r => r.Save(It.IsAny<Order>()));

        Assert.Throws<InvalidOperationException>(() => service.CancelOrder(order.Id));
    }
}