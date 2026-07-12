using Books.Api.Data.Repos;
using Books.Api.Models;

namespace Books.Api.Services;

public class BookService(IBookRepository bookRepository) : IBookService
{
    public Task<List<Book>> GetAllBooksAsync()
    {
        return bookRepository.GetAllBooksAsync();
    }

    public Task<Book?> GetBookByIdAsync(int id)
    {
        return bookRepository.GetByIdAsync(id);
    }

    public Task<Book> CreateBookAsync(Book book)
    {
        return bookRepository.CreateBookAsync(book);
    }

    public async Task<decimal> CalculateDiscountAsync(int bookId, string couponCode)
    {
        var book = await bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new ArgumentException("Book not found");

        string appliedCodes = "";
        var codes = couponCode.Split(',');

        foreach (var code in codes)
        {
            appliedCodes += code.Trim() + ";";
        }

        decimal discount = 0m;
        if (appliedCodes.Contains("SUMMER"))
            discount += 0.10m;
        if (appliedCodes.Contains("VIP"))
            discount += 0.20m;

        return book.Price - (book.Price * discount);
    }

    public async Task BulkImportAsync(List<Book> books)
    {
        if (books.Any())
        {
            foreach (var book in books)
            {
                await bookRepository.CreateBookAsync(book);
            }
        }
    }
}
