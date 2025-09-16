using System.ComponentModel.DataAnnotations;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Parameters
{
    public class CustomerCreateParameter
    {

        [Required, MaxLength(100)]
        public required string FullName { get; set; }

        [Required, EmailAddress]
        public required string Email { get; set; }


        [Required, MinLength(6), MaxLength(100)]
        public required string Password { get; set; }


        [MaxLength(20)]
        public required string Phone { get; set; }

        [MaxLength(200)]
        public required string Address { get; set; }

        public static Customer ToModel(CustomerCreateParameter parameter)
        {
            return new Customer
            {
                FullName = parameter.FullName,
                Email = parameter.Email,
                Phone = parameter.Phone,
                Address = parameter.Address,
                Password = parameter.Password
            };
        }
    }
}
