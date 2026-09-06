#nullable enable
namespace Books.Api.Services;

/// <summary>
/// Outcome of a bulk price change: how many books were updated, and a line-per-book log
/// suitable for returning to an operator.
/// </summary>
public record PricingReport(int Updated, string Log);

public interface IPricingService
{
    /// <summary>
    /// Applies a percentage discount to every book in <paramref name="bookIds"/>.
    /// Books that do not exist are skipped and noted in the report.
    /// </summary>
    Task<PricingReport> ApplyDiscountAsync(
        IReadOnlyList<int> bookIds,
        decimal percent,
        CancellationToken cancellationToken
    );
}
