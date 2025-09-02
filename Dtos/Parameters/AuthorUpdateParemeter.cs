using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Parameters
{
    public class AuthorUpdateParameter
    {
        public string? Name { get; set; }

        public string? Biography { get; set; }

        public static Author ToModel(Author author, AuthorUpdateParameter parameter)
        {
            author.Name = parameter.Name ?? author.Name;
            author.Biography = parameter.Biography ?? author.Biography;
            return author;
        }
    }
}
