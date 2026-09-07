#nullable enable
using Books.Api.Data;
using Books.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Services;

public class ReservationService(AppDbContext context) : IReservationService
{
    public async Task<Reservation> ReserveAsync(
        int bookId,
        string memberId,
        CancellationToken cancellationToken
    )
    {
        var book =
            await context.Books.SingleOrDefaultAsync(b => b.Id == bookId, cancellationToken)
            ?? throw new BookNotFoundException(bookId);

        if (!book.IsAvailable)
        {
            throw new InvalidOperationException($"Book {bookId} is not available.");
        }

        book.IsAvailable = false;

        var reservation = new Reservation
        {
            BookId = bookId,
            MemberId = memberId,
            ReservedAt = DateTime.Now,
        };

        context.Reservations.Add(reservation);
        await context.SaveChangesAsync(cancellationToken);

        return reservation;
    }

    public Task<Reservation?> GetByIdAsync(int reservationId, CancellationToken cancellationToken)
    {
        return context.Reservations.SingleOrDefaultAsync(
            r => r.Id == reservationId,
            cancellationToken
        );
    }
}
