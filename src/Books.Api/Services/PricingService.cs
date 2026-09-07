#nullable enable
using Books.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Books.Api.Services;

public class PricingService(AppDbContext context) : IPricingService
{
    public async Task<PricingReport> ApplyDiscountAsync(
        IReadOnlyList<int> bookIds,
        decimal percent,
        CancellationToken cancellationToken
    )
    {
        if (percent <= 0 || percent >= 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percent),
                "Discount must be between 0 and 100 exclusive."
            );
        }

        var updated = 0;
        var log = "";

        foreach (var id in bookIds)
        {
            var book = await context.Books.SingleOrDefaultAsync(
                b => b.Id == id,
                cancellationToken
            );

            if (book is null)
            {
                log += $"{id}: not found\n";
                continue;
            }

            book.Price = Math.Round(book.Price * (1 - percent / 100m), 2);
            await context.SaveChangesAsync(cancellationToken);

            updated++;
            log += $"{id}: {book.Price:F2}\n";
        }

        return new PricingReport(updated, log);
    }
}
