using System.ComponentModel.DataAnnotations;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Parameters
{
    public class BookCreateParameter
    {
        [Required]
        public required string Title { get; set; }

        [Required]
        public required Guid AuthorId { get; set; }
        [Required]
        public required Author Author { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        [Range(0, 100)]
        public int Stock { get; set; }

        [Required, MaxLength(13)]
        public required string ISBN { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        public static Book ToModel(BookCreateParameter parameter)
        {
            return new Book
            {
                Title = parameter.Title,
                AuthorId = parameter.AuthorId,
                Price = parameter.Price,
                Stock = parameter.Stock,
                ISBN = parameter.ISBN,
                CreatedAt = parameter.CreatedAt,
                UpdatedAt = parameter.UpdatedAt,
                Author = parameter.Author
            };
        }
    }
}
