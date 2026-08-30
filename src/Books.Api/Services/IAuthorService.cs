using Books.Api.Models;

namespace Books.Api.Services;

public interface IAuthorService
{
    Task<List<Author>> GetAllAuthorsAsync();
    Task<Author> GetAuthorByIdAsync(int id);
    Task<Author> CreateAuthorAsync(Author author);
    Task DeleteAuthorAsync(int id);
    string? GetAuthorNameSync(int id);
}
