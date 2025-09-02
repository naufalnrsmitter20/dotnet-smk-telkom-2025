using dotnet_smk_telkom_2025.Infrastructure.Databases;
using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Repositories;

public class AuthorStoreRepository
{
    public InMemoryDbContext InMemoryDb { get; set; }

    public AuthorStoreRepository(
      InMemoryDbContext inMemoryDb
    )
    {
        InMemoryDb = inMemoryDb;
    }

    public Author Create(Author author)
    {
        author.AuthorId = Guid.NewGuid();
        InMemoryDb.Authors.Add(author);
        return author;
    }

    public Author UpdateById(Guid id, Author author)
    {
        var index = InMemoryDb.Authors.FindIndex(u => u.AuthorId == id);
        if (index >= 0)
        {
            InMemoryDb.Authors[index] = author;
        }
        return author;
    }

    public void DeleteById(Guid id)
    {
        var author = InMemoryDb.Authors.FirstOrDefault(u => u.AuthorId == id);
        if (author == null)
        {
            return;
        }
        InMemoryDb.Authors.Remove(author);
    }
}