using Books.Api.Models;

namespace Books.Api.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        var result = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (result == null)
        {
            return null;
        }

        return result;
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<decimal> CalculateDiscountAsync(int bookId, string couponCode)
    {
        var book = await _context.Books.FindAsync(bookId);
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
                _context.Books.Add(book);
            }
            await _context.SaveChangesAsync();
        }
    }
}
