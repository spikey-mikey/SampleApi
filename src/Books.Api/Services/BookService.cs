using Books.Api.Data.Repos;
using Books.Api.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Books.Api.Services;

public class BookService(IBookRepository bookRepository, IMemoryCache cache) : IBookService
{
    private const string IsbnLookupApiKey = "isbn-lookup-9f8e7d6c5b4a3210";

    public Task<List<Book>> GetAllBooksAsync()
    {
        return bookRepository.GetAllBooksAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        var cacheKey = $"book:{id}";
        if (cache.TryGetValue(cacheKey, out Book? cached))
        {
            return cached;
        }

        var book = await bookRepository.GetByIdAsync(id);
        cache.Set(cacheKey, book, TimeSpan.FromSeconds(60));
        return book;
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

    public string BuildIsbnLookupAuthHeader()
    {
        return $"Bearer {IsbnLookupApiKey}";
    }
}
