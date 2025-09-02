using dotnet_smk_telkom_2025.Infrastructure.Databases;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Repositories;

public class CustomerStoreRepository
{
    public InMemoryDbContext InMemoryDb { get; set; }

    public CustomerStoreRepository(
      InMemoryDbContext inMemoryDb
    )
    {
        InMemoryDb = inMemoryDb;
    }

    public Customer Create(Customer customer)
    {
        customer.CustomerId = Guid.NewGuid();
        InMemoryDb.Customers.Add(customer);
        return customer;
    }

    public Customer UpdateById(Guid id, Customer customer)
    {
        var index = InMemoryDb.Customers.FindIndex(u => u.CustomerId == id);
        if (index >= 0)
        {
            InMemoryDb.Customers[index] = customer;
        }
        return customer;
    }

    public void DeleteById(Guid id)
    {
        var customer = InMemoryDb.Customers.FirstOrDefault(u => u.CustomerId == id);
        if (customer == null)
        {
            return;
        }
        InMemoryDb.Customers.Remove(customer);
    }
}