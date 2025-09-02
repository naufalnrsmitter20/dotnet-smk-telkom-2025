using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Infrastructure.Databases;

public class InMemoryDbContext
{
    public List<Author> Authors { get; set; } = [];
    public List<Book> Books { get; set; } = [];
    public List<Customer> Customers { get; set; } = [];
}