using Books.Api.Models;

namespace Books.Api.Data.Repos;

public interface IBookRepository
{
    Task<Book> GetByIdAsync(int bookId);
    Task<List<Book>> GetAllBooksAsync();
    Task<Book> CreateBookAsync(Book book);
}
