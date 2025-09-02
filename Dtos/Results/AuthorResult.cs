using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Results;

public class AuthorResult
{
    public Guid AuthorId { get; set; }
    public string Name { get; set; }
    public string Biography { get; set; }

    public AuthorResult(
      Author author
    )
    {
        AuthorId = author.AuthorId;
        Name = author.Name;
        Biography = author.Biography;
    }

    public static List<AuthorResult> MapModels(
      List<Author> authors
    )
    {
        return authors.Select(author => new AuthorResult(author)).ToList();
    }
}
