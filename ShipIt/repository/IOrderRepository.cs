using ShipIt.model;

namespace ShipIt.repository;

public interface IOrderRepository
{
    public Order CreateOrder(string customerEmail, List<OrderItem> items);

    public Order GetById(Guid orderId);

    public void Save(Order order);
}