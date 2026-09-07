#nullable enable
namespace Books.Api.Services;

public class BookNotFoundException(int bookId)
    : Exception($"Book {bookId} was not found.")
{
    public int BookId { get; } = bookId;
}
