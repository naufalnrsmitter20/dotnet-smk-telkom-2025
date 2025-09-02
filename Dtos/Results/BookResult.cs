using dotnet_smk_telkom_2025.Models;

namespace dotnet_smk_telkom_2025.Dtos.Results;

public class BookResult
{
  public Guid BookId { get; set; }
  public string Title { get; set; }
  public Guid AuthorId { get; set; }
  public decimal Price { get; set; }
  public int Stock { get; set; }
  public string ISBN { get; set; }

  public BookResult(
    Book book
  )
  {
    BookId = book.BookId;
    Title = book.Title;
    AuthorId = book.AuthorId;
    Price = book.Price;
    Stock = book.Stock;
    ISBN = book.ISBN;
  }

  public static List<BookResult> MapModels(
    List<Book> books
  )
  {
    return books.Select(book => new BookResult(book)).ToList();
  }
}