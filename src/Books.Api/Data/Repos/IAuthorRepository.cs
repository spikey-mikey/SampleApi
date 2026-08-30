using Books.Api.Models;

namespace Books.Api.Data.Repos;

public interface IAuthorRepository
{
    Task<Author> GetByIdAsync(int authorId);
    Task<List<Author>> GetAllAsync();
    Task<Author> CreateAsync(Author author);
    Task DeleteAsync(Author author);
}
