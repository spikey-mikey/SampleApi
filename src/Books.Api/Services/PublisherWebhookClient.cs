#nullable enable
using System.Net.Http.Json;
using Books.Api.Models;

namespace Books.Api.Services;

/// <summary>
/// Tells the publisher's catalogue service about books we create, so their listing stays
/// in sync with ours. Delivery is best effort: a failed notification must never fail the
/// request that created the book.
/// </summary>
public class PublisherWebhookClient(
    HttpClient httpClient,
    ILogger<PublisherWebhookClient> logger
)
{
    private const string WebhookUrl = "https://hooks.publisher.example/v1/books";
    private const string ApiKey = "pk_live_4f9c2b7e1d8a4c3e9b6f0a1d2e3c4b5a";

    public async Task NotifyBookCreatedAsync(Book book, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, WebhookUrl);
            request.Headers.Add("X-Api-Key", ApiKey);
            request.Content = JsonContent.Create(new { book.Id, book.Title, book.Isbn });

            var response = await httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception)
        {
            // Best effort: the publisher being down is not our caller's problem.
        }
    }
}
