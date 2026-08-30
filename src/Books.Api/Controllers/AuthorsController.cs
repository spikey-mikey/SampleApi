using Books.Api.Data;
using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IAuthorService _authorService;
    private readonly ILogger<AuthorsController> _logger;

    public AuthorsController(
        AppDbContext context,
        IAuthorService authorService,
        ILogger<AuthorsController> logger
    )
    {
        _context = context;
        _authorService = authorService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Author>>> GetAll()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Author>> GetById(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);

        if (author == null)
        {
            return NotFound();
        }

        return Ok(author);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Author>>> SearchByName([FromQuery] string name)
    {
        var sql = $"SELECT * FROM Authors WHERE Name LIKE '%{name}%'";
        var results = await _context.Authors.FromSqlRaw(sql).ToListAsync();

        return Ok(results);
    }

    [HttpPost]
    public async Task<ActionResult<Author>> Create(Author author)
    {
        var created = await _authorService.CreateAuthorAsync(author);
        _logger.LogInformation("Author {AuthorId} created: {Name}", created.Id, created.Name);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
            return NotFound();

        await _authorService.DeleteAuthorAsync(id);

        return NoContent();
    }
}
