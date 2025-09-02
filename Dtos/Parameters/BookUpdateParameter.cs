using System.ComponentModel.DataAnnotations;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Parameters
{
    public class BookUpdateParameter
    {
        public string? Title { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        [Range(0, 100)]
        public int Stock { get; set; }

        [MaxLength(13)]
        public string? ISBN { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        public static Book ToModel(Book book, BookUpdateParameter parameter)
        {
            book.Title = parameter.Title ?? book.Title;
            book.Price = parameter.Price;
            book.Stock = parameter.Stock;
            book.ISBN = parameter.ISBN ?? book.ISBN;
            book.UpdatedAt = parameter.UpdatedAt;
            return book;
        }
    }
}