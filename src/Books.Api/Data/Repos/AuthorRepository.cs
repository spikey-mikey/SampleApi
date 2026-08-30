using Books.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Data.Repos;

public class AuthorRepository(AppDbContext context) : IAuthorRepository
{
    public Task<Author> GetByIdAsync(int authorId)
    {
        return context.Authors.SingleOrDefaultAsync(x => x.Id == authorId);
    }

    public Task<List<Author>> GetAllAsync()
    {
        return context.Authors.ToListAsync();
    }

    public async Task<Author> CreateAsync(Author author)
    {
        await context.AddAsync(author);
        await context.SaveChangesAsync();
        return author;
    }

    public async Task DeleteAsync(Author author)
    {
        context.Authors.Remove(author);
        await context.SaveChangesAsync();
    }
}
