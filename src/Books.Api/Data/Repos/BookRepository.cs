using Books.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Data.Repos;

public class BookRepository(AppDbContext context) : IBookRepository
{
    public async Task<Book> CreateBookAsync(Book book)
    {
        await context.AddAsync(book);
        await context.SaveChangesAsync();
        return book;
    }

    public Task<List<Book>> GetAllBooksAsync()
    {
        return context.Books.ToListAsync();
    }

    public Task<Book> GetByIdAsync(int bookId)
    {
        return context.Books.SingleOrDefaultAsync(x => x.Id == bookId);
    }
}
