using System.ComponentModel.DataAnnotations;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Parameters
{
    public class AuthorCreateParameter
    {
        [Required]
        public required string Name { get; set; }

        [Required]
        public required string Biography { get; set; }

        public ICollection<Book>? Books { get; set; }

        public static Author ToModel(AuthorCreateParameter parameter)
        {
            return new Author
            {
                Name = parameter.Name,
                Biography = parameter.Biography,
                Books = parameter.Books
            };
        }
    }
}
