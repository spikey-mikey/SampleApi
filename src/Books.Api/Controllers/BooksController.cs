using System.Text.RegularExpressions;
using Books.Api.Data;
using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(
        AppDbContext context,
        IBookService bookService,
        ILogger<BooksController> logger
    )
    {
        _context = context;
        _bookService = bookService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAll()
    {
        var books = await _bookService.GetAllBooksAsync();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    private static readonly Regex IsbnPattern = new("^[0-9]{13}$", RegexOptions.Compiled);

    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book book)
    {
        if (!IsbnPattern.IsMatch(book.Isbn ?? string.Empty))
        {
            return BadRequest("ISBN must be exactly 13 numeric digits.");
        }

        var existing = await _context.Books.FirstOrDefaultAsync(b => b.Isbn == book.Isbn);

        if (existing != null)
        {
            return Conflict("A book with this ISBN already exists.");
        }

        var created = await _bookService.CreateBookAsync(book);
        _logger.LogInformation("Book {BookId} created: {Title}", created.Id, created.Title);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}/price")]
    public async Task<IActionResult> UpdatePrice(int id, [FromBody] decimal newPrice)
    {
        var book = await _context.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        if (newPrice < 0)
            return BadRequest("Price cannot be negative.");

        if (newPrice > 9999.99m)
            return BadRequest("Price exceeds maximum allowed value.");

        book.Price = newPrice;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Book {BookId} price updated to {NewPrice}", id, newPrice);

        return NoContent();
    }

    [HttpGet("search")]
    public async Task<ActionResult<PagedResult<Book>>> Search(
        [FromQuery] string? title,
        [FromQuery] string? author,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20
    )
    {
        IQueryable<Book> query = _context.Books;

        if (!string.IsNullOrEmpty(title))
        {
            query = query.Where(b => b.Title.Contains(title));
        }

        if (!string.IsNullOrEmpty(author))
        {
            query = query.Where(b => b.Author.Contains(author));
        }

        var totalCount = await query.CountAsync();
        var results = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Ok(
            new PagedResult<Book>
            {
                Items = results,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
            }
        );
    }

    [HttpGet("with-authors")]
    public async Task<ActionResult<List<Book>>> GetAllWithAuthors()
    {
        var books = await _context.Books.ToListAsync();

        foreach (var book in books)
        {
            if (book.AuthorId.HasValue)
            {
                var author = await _context.Authors.FindAsync(book.AuthorId.Value);
                book.Author = author?.Name ?? book.Author;
            }
        }

        return Ok(books);
    }

    [HttpPost("import")]
    public async Task<IActionResult> BulkImport([FromBody] List<Book> books)
    {
        var apiKey = "sk-proj-abc123DEF456ghi789JKL012mno345PQR678stu901VWX";

        if (Request.Headers.TryGetValue("X-Api-Key", out var key) && key == apiKey)
        {
            await _bookService.BulkImportAsync(books);
            return Accepted();
        }

        return Unauthorized();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
