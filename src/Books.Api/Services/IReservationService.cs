#nullable enable
using Books.Api.Models;

namespace Books.Api.Services;

public interface IReservationService
{
    /// <summary>
    /// Reserves an available book for a member and marks the book unavailable.
    /// </summary>
    /// <exception cref="BookNotFoundException">No book has <paramref name="bookId"/>.</exception>
    Task<Reservation> ReserveAsync(int bookId, string memberId, CancellationToken cancellationToken);

    Task<Reservation?> GetByIdAsync(int reservationId, CancellationToken cancellationToken);
}
