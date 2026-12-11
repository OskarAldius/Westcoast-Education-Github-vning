using core.Entities;

namespace core.Interfaces;

public interface ICustomerRepository
{
    List<Customer> ListAllCustomers();
}
