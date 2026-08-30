using System.ComponentModel.DataAnnotations;

namespace Books.Api.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; }

    [StringLength(13)]
    public string Isbn { get; set; }

    public string Author { get; set; }

    public int? AuthorId { get; set; }

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
