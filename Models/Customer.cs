using System.ComponentModel.DataAnnotations;

namespace dotnet_smk_telkom_2025.Models
{
    public class Customer
    {
        [Key]
        public Guid CustomerId { get; set; }

        [Required, MaxLength(100)]
        public required string FullName { get; set; }

        [Required, EmailAddress]
        public required string Email { get; set; }

        [MaxLength(20)]
        public required string Phone { get; set; }

        [MaxLength(200)]
        public required string Address { get; set; }
    }
}
