using ShipIt.model;

namespace ShipIt.repository;

public interface ICustomerRepository
{
    public Customer GetByEmail(string email);
}