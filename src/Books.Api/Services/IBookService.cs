using Books.Api.Data;
using Books.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooksAsync();
    Task<Book> GetBookByIdAsync(int id);
    Task<Book> CreateBookAsync(Book book);
    Task<decimal> CalculateDiscountAsync(int bookId, string couponCode);
    Task BulkImportAsync(List<Book> books);
    string BuildIsbnLookupAuthHeader();
}
