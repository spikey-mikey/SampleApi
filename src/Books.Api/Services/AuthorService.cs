using Books.Api.Data;
using Books.Api.Data.Repos;
using Books.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Services;

public class AuthorService(IAuthorRepository authorRepository, AppDbContext context) : IAuthorService
{
    public Task<List<Author>> GetAllAuthorsAsync()
    {
        return authorRepository.GetAllAsync();
    }

    public Task<Author> GetAuthorByIdAsync(int id)
    {
        return authorRepository.GetByIdAsync(id);
    }

    public Task<Author> CreateAuthorAsync(Author author)
    {
        return authorRepository.CreateAsync(author);
    }

    public async Task DeleteAuthorAsync(int id)
    {
        var author = await authorRepository.GetByIdAsync(id);
        if (author == null)
            return;

        // Detach this author's books rather than removing them, so a book's sales
        // history survives the author record being deleted.
        var books = await context.Books.Where(b => b.AuthorId == id).ToListAsync();
        foreach (var book in books)
        {
            book.AuthorId = null;
        }

        await authorRepository.DeleteAsync(author);
    }

    public string? GetAuthorNameSync(int id)
    {
        return GetAuthorByIdAsync(id).Result?.Name;
    }
}
