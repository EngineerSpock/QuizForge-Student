using System;
using System.Threading;
using System.Threading.Tasks;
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
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), Arg.Any<CancellationToken>())
            .Returns(
                Task.FromException<string?>(new FeedbackUnavailableException("Unavailable")));

        var text = await service.GetAsync(attempt, CancellationToken.None);

        Assert.That(text, Is.EqualTo(ExpectedFallback));
        Assert.That(attempt.Result.Score, Is.EqualTo(2));
        Assert.That(attempt.Result.Passed, Is.False);
        _ = provider.Received(2).GenerateAsync(Arg.Any<FeedbackRequest>(),
                                             Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GetAsync_ProviderUnavailableThenSucceeds_RetriesSameRequest()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        var requests = new List<FeedbackRequest>();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                requests.Add(call.Arg<FeedbackRequest>());
                return requests.Count == 1
                    ? Task.FromException<string?>(new FeedbackUnavailableException("Unavailable"))
                    : Task.FromResult<string?>("Feedback from the retry.");
            });

        var text = await service.GetAsync(attempt, CancellationToken.None);

        Assert.That(text, Is.EqualTo("Feedback from the retry."));
        Assert.That(requests, Has.Count.EqualTo(2));
        Assert.That(requests[1], Is.SameAs(requests[0]));
        _ = provider.Received(2).GenerateAsync(Arg.Any<FeedbackRequest>(),
                                             Arg.Any<CancellationToken>());
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public async Task GetAsync_EmptyResponse_ReturnsAuthorFallback(string? response)
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(response));

        var text = await service.GetAsync(attempt, CancellationToken.None);

        Assert.That(text, Is.EqualTo(ExpectedFallback));
        _ = provider.Received(1).GenerateAsync(Arg.Any<FeedbackRequest>(),
                                             Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GetAsync_CallerCancels_CancelsProviderOperation()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        using var cancellation = new CancellationTokenSource();
        var reactionGuard = TimeSpan.FromSeconds(2);
        var providerDelay = StudyFeedbackService.DefaultTimeout + reactionGuard;
        var started = new TaskCompletionSource<CancellationToken>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                var providerToken = call.ArgAt<CancellationToken>(1);
                started.TrySetResult(providerToken);
                await Task.Delay(providerDelay, providerToken);
                return (string?)"Feedback";
            });

        var running = service.GetAsync(attempt, cancellation.Token);
        try
        {
            var providerToken = await started.Task.WaitAsync(reactionGuard);
            Assert.That(providerToken.IsCancellationRequested, Is.False);

            cancellation.Cancel();

            Assert.That(providerToken.IsCancellationRequested, Is.True);
            Assert.That(async () => await running.WaitAsync(reactionGuard),
                        Throws.InstanceOf<OperationCanceledException>());
            await provider.Received(1).GenerateAsync(
                Arg.Any<FeedbackRequest>(), Arg.Any<CancellationToken>());
        }
        finally
        {
            cancellation.Cancel();
            try
            {
                await running.WaitAsync(providerDelay + reactionGuard);
            }
            catch (OperationCanceledException)
            {
                // Drain the canceled operation; assertions above decide the result.
            }
        }
    }

    [Test]
    public void GetAsync_UnexpectedProviderFailure_PropagatesFailure()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<string?>(new InvalidOperationException("Defect")));

        Assert.That(async () => await service.GetAsync(attempt, CancellationToken.None),
                    Throws.TypeOf<InvalidOperationException>());
        _ = provider.Received(1).GenerateAsync(Arg.Any<FeedbackRequest>(),
                                             Arg.Any<CancellationToken>());
    }
}
