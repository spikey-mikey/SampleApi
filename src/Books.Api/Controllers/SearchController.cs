#nullable enable
using Books.Api.Data;
using Books.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SearchController : ControllerBase
{
    private readonly AppDbContext _context;

    public SearchController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Full-text search over book titles and authors.
    /// </summary>
    /// <param name="q">Text to look for in the title or author. Required.</param>
    [HttpGet]
    public async Task<ActionResult<List<Book>>> Get([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("q is required.");
        }

        var sql = $"SELECT * FROM Books WHERE Title LIKE '%{q}%' OR Author LIKE '%{q}%'";
        var results = await _context.Books.FromSqlRaw(sql).ToListAsync();

        return Ok(results);
    }
}
