#nullable enable
using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers;

public record ReserveRequest(int BookId, string MemberId);

[ApiController]
[Route("api/v1/[controller]")]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<Reservation>> GetById(int id, CancellationToken cancellationToken)
    {
        var reservation = await reservationService.GetByIdAsync(id, cancellationToken);

        if (reservation is null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpPost]
    public async Task<ActionResult<Reservation>> Create(
        [FromBody] ReserveRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request.BookId <= 0 || string.IsNullOrWhiteSpace(request.MemberId))
        {
            return BadRequest("bookId and memberId are required.");
        }

        try
        {
            var reservation = await reservationService.ReserveAsync(
                request.BookId,
                request.MemberId,
                cancellationToken
            );

            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }
        catch (BookNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Ok(new { message = ex.Message });
        }
    }
}
