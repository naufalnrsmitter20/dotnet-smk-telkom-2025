using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Results;

public class CustomerResult
{
    public Guid CustomerId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }

    public CustomerResult(
      Customer customer
    )
    {
        CustomerId = customer.CustomerId;
        FullName = customer.FullName;
        Email = customer.Email;
        Phone = customer.Phone;
        Address = customer.Address;
    }

    public static List<CustomerResult> MapModels(
      List<Customer> customers
    )
    {
        return customers.Select(customer => new CustomerResult(customer)).ToList();
    }
}
