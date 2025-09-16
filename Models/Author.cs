using System.ComponentModel.DataAnnotations;

namespace dotnet_smk_telkom_2025.Models
{
    public class Author : Base
    {
        [Key]
        public Guid AuthorId { get; set; }

        [Required, MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(500)]
        public required string Biography { get; set; }

        // Relasi: 1 Author punya banyak Book
        public ICollection<Book>? Books { get; set; }
    }
}
