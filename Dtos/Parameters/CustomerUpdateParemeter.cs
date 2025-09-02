using System.ComponentModel.DataAnnotations;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Parameters
{
    public class CustomerUpdateParameter
    {

        [Required, MaxLength(100)]
        public string? FullName { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        public static Customer ToModel(Customer customer, CustomerUpdateParameter parameter)
        {
            customer.FullName = parameter.FullName ?? customer.FullName;
            customer.Phone = parameter.Phone ?? customer.Phone;
            customer.Address = parameter.Address ?? customer.Address;
            return customer;
        }
    }
}
