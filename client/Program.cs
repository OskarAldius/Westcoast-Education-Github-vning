using core.Interfaces;
using infrastructure.Repositories;

namespace client;

class Program
{
    static void Main(string[] args)
    {
        ICustomerRepository repo = new CustomerRepository();
        var customers = repo.ListAllCustomers();

        foreach (var customer in customers)
        {
            System.Console.WriteLine($"{customer.FirstName} {customer.LastName}");

        }
    }
}
