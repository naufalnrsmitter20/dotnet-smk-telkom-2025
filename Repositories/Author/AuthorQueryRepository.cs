using dotnet_smk_telkom_2025.Infrastructure.Databases;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Repositories;

public class AuthorQueryRepository
{
    public InMemoryDbContext InMemoryDb { get; set; }

    public AuthorQueryRepository(
      InMemoryDbContext inMemoryDb
    )
    {
        InMemoryDb = inMemoryDb;
    }

    public List<Author> FindAll()
    {
        return InMemoryDb.Authors;
    }

    public Author FindOneById(Guid id)
    {
        return InMemoryDb.Authors.FirstOrDefault(u => u.AuthorId == id)!;
    }
}