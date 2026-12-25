using NSubstitute;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class StudyFeedbackServiceFailureTests
{
    private static string ExpectedFallback =>
        "q3: The correct option for q3 is B." + Environment.NewLine +
        "q4: The correct option for q4 is A.";

    [Test]
    public async Task GetAsync_ProviderUnavailable_ReturnsAuthorFallback()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), CancellationToken.None)
            .Returns(
                Task.FromException<string?>(new FeedbackUnavailableException("Unavailable")));

        var text = await service.GetAsync(attempt, CancellationToken.None);

        Assert.That(text, Is.EqualTo(ExpectedFallback));
        Assert.That(attempt.Result.Score, Is.EqualTo(2));
        Assert.That(attempt.Result.Passed, Is.False);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public async Task GetAsync_EmptyResponse_ReturnsAuthorFallback(string? response)
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), CancellationToken.None)
            .Returns(Task.FromResult(response));

        var text = await service.GetAsync(attempt, CancellationToken.None);

        Assert.That(text, Is.EqualTo(ExpectedFallback));
    }

    [Test]
    public void GetAsync_ProviderCancels_PropagatesCancellation()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        using var cancellation = new CancellationTokenSource();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), cancellation.Token).Returns(_ =>
        {
            cancellation.Cancel();
            return Task.FromCanceled<string?>(cancellation.Token);
        });

        Assert.That(async () => await service.GetAsync(attempt, cancellation.Token),
                    Throws.InstanceOf<OperationCanceledException>());
    }

    [Test]
    public void GetAsync_UnexpectedProviderFailure_PropagatesFailure()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), CancellationToken.None)
            .Returns(Task.FromException<string?>(new InvalidOperationException("Defect")));

        Assert.That(async () => await service.GetAsync(attempt, CancellationToken.None),
                    Throws.TypeOf<InvalidOperationException>());
    }
}
