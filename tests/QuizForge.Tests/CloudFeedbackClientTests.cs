using System.Net;
using System.Text;
using System.Text.Json;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class CloudFeedbackClientTests
{
    private static FeedbackRequest Request() =>
        new("learner-a", "course-testing", "quiz-testing-final", 2, 4, false,
            Array.AsReadOnly(new[] { new FeedbackReviewItem("q3", "B", "Explanation") }));

    [Test]
    public async Task GenerateAsync_ValidGatewayResponse_SendsContextAndReturnsFeedback()
    {
        string? body = null;
        Uri? uri = null;
        HttpMethod? method = null;
        using var handler = new Handler(async (request, token) =>
        {
            body = await request.Content!.ReadAsStringAsync(token);
            uri = request.RequestUri;
            method = request.Method;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"feedback\":\"Review q3.\"}", Encoding.UTF8,
                                            "application/json")
            };
        });
        using var http = Client(handler);

        var text = await new CloudFeedbackClient(http).GenerateAsync(Request(),
            CancellationToken.None);

        Assert.That(text, Is.EqualTo("Review q3."));
        Assert.That(uri!.AbsoluteUri, Is.EqualTo("https://gateway.example/feedback"));
        Assert.That(method, Is.EqualTo(HttpMethod.Post));
        using var json = JsonDocument.Parse(body!);
        Assert.That(json.RootElement.GetProperty("courseId").GetString(),
                    Is.EqualTo("course-testing"));
        Assert.That(json.RootElement.GetProperty("score").GetInt32(), Is.EqualTo(2));
        Assert.That(json.RootElement.GetProperty("reviewItems")[0]
                                    .GetProperty("questionId").GetString(),
                    Is.EqualTo("q3"));
    }

    [TestCase(408)]
    [TestCase(429)]
    [TestCase(503)]
    public void GenerateAsync_UnavailableStatus_MapsToKnownFailure(int status)
    {
        using var handler = new Handler((_, _) =>
            Task.FromResult(new HttpResponseMessage((HttpStatusCode)status)));
        using var http = Client(handler);

        Assert.That(async () => await new CloudFeedbackClient(http)
                                     .GenerateAsync(Request(), CancellationToken.None),
                    Throws.TypeOf<FeedbackUnavailableException>());
    }

    [TestCase(400)]
    [TestCase(401)]
    public void GenerateAsync_InvalidRequestOrCredentials_PreservesHttpFailure(int status)
    {
        using var handler = new Handler((_, _) =>
            Task.FromResult(new HttpResponseMessage((HttpStatusCode)status)));
        using var http = Client(handler);

        Assert.That(async () => await new CloudFeedbackClient(http)
                                     .GenerateAsync(Request(), CancellationToken.None),
                    Throws.TypeOf<HttpRequestException>());
    }

    [Test]
    public void GenerateAsync_TransportFailure_MapsToKnownFailure()
    {
        using var handler = new Handler((_, _) =>
            Task.FromException<HttpResponseMessage>(new HttpRequestException("Offline")));
        using var http = Client(handler);

        Assert.That(async () => await new CloudFeedbackClient(http)
                                     .GenerateAsync(Request(), CancellationToken.None),
                    Throws.TypeOf<FeedbackUnavailableException>());
    }

    [Test]
    public void GenerateAsync_TimeoutWithoutCallerCancellation_MapsToKnownFailure()
    {
        using var handler = new Handler((_, _) =>
            Task.FromException<HttpResponseMessage>(new TaskCanceledException("Timeout")));
        using var http = Client(handler);

        Assert.That(async () => await new CloudFeedbackClient(http)
                                     .GenerateAsync(Request(), CancellationToken.None),
                    Throws.TypeOf<FeedbackUnavailableException>());
    }

    [Test]
    public void GenerateAsync_CallerCancelsDuringRequest_PreservesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        using var handler = new Handler((_, token) =>
        {
            cancellation.Cancel();
            return Task.FromCanceled<HttpResponseMessage>(token);
        });
        using var http = Client(handler);

        Assert.That(async () => await new CloudFeedbackClient(http)
                                     .GenerateAsync(Request(), cancellation.Token),
                    Throws.InstanceOf<OperationCanceledException>());
    }

    private static HttpClient Client(HttpMessageHandler handler) =>
        new(handler) { BaseAddress = new Uri("https://gateway.example/") };

    private sealed class Handler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
            => send(request, cancellationToken);
    }
}
