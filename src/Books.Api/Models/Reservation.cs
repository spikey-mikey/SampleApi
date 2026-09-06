#nullable enable
using System.ComponentModel.DataAnnotations;

namespace Books.Api.Models;

public class Reservation
{
    public int Id { get; set; }

    public int BookId { get; set; }

    [Required]
    [StringLength(64)]
    public string MemberId { get; set; } = string.Empty;

    public DateTime ReservedAt { get; set; }
}
