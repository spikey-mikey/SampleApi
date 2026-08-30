using System.ComponentModel.DataAnnotations;

namespace Books.Api.Models;

public class Author
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; }

    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
