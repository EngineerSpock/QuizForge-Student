using System.Net;
using System.Net.Http.Json;

namespace QuizForge;

// HTTP gateway contract: POST feedback with FeedbackRequest.
// Response JSON: { "feedback": string | null }.
// The host owns HttpClient and configures the gateway address and authentication.
public sealed class CloudFeedbackClient : IStudyFeedbackProvider
{
    private readonly HttpClient _httpClient;

    public CloudFeedbackClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string?> GenerateAsync(FeedbackRequest request, CancellationToken ct)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("feedback", request, ct);
            if (response.StatusCode is HttpStatusCode.RequestTimeout
                    or HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500)
                throw new FeedbackUnavailableException("The feedback provider is unavailable.");

            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<FeedbackResponse>(ct);
            return body?.Feedback;
        }
        catch (HttpRequestException exception) when (exception.StatusCode is null)
        {
            throw new FeedbackUnavailableException(
                "The feedback provider could not be reached.", exception);
        }
        catch (OperationCanceledException exception) when (!ct.IsCancellationRequested)
        {
            throw new FeedbackUnavailableException("The feedback provider timed out.",
                exception);
        }
    }

    private sealed record FeedbackResponse(string? Feedback);
}
