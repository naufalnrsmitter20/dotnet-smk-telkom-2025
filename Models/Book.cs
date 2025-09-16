using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_smk_telkom_2025.Models
{
    public class Book : Base
    {
        [Key]
        public Guid BookId { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(13)]
        public required string ISBN { get; set; }

        [Required]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        // [Required]
        // public DateTime CreatedAt { get; set; }

        // [Required]
        // public DateTime UpdatedAt { get; set; }

        // Relasi ke Author
        public required Guid AuthorId { get; set; }
        public required Author Author { get; set; }
    }
}
