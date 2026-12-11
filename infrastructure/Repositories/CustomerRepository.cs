using core.Entities;
using core.Interfaces;

namespace infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    public List<Customer> ListAllCustomers()
    {
        List<Customer> customers = [];
        customers.Add(new Customer { Id = 1, FirstName = "Nisse", LastName = "Nisse" });
        customers.Add(new Customer { Id = 2, FirstName = "Kalle", LastName = "Anka" });
        customers.Add(new Customer { Id = 3, FirstName = "Musse", LastName = "Pigg" });

        return customers;
    }
}
