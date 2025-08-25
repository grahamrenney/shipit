using ShipIt.model;
using ShipIt.repository;

namespace ShipIt.service;

public class OrderService
{
    private readonly ICustomerRepository _customerRepo;
    private readonly IOrderRepository _orderRepo;

    public OrderService(ICustomerRepository customerRepo, IOrderRepository orderRepo)
    {
        _customerRepo = customerRepo;
        _orderRepo = orderRepo;
    }

    public Order CreateOrder(string customerEmail, List<OrderItem> items)
    {
        var customer = _customerRepo.GetByEmail(customerEmail);

        // Delegate the business logic to the domain object itself
        var order = new Order(customerEmail, items);

        if (customer.IsVip)
        {
            // this is done here because Order should not need to know about customer state
            order.ApplyVipDiscount();
        }

        _orderRepo.Save(order);
        return order;
    }

    public void CancelOrder(Guid orderId)
    {
        var order = _orderRepo.GetById(orderId);

        // The service tells the order to cancel itself. The order enforces the rules.
        order.Cancel();

        _orderRepo.Save(order);
    }
}