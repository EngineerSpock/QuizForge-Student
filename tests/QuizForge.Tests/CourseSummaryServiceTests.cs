using NSubstitute;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class CourseSummaryServiceTests
{
    private ICourseCatalog _catalog = null!;
    private IProgressStore _progress = null!;
    private IQuizAttemptStore _attempts = null!;
    private CourseSummaryService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _catalog = Substitute.For<ICourseCatalog>();
        _catalog.Get("course-testing").Returns(CourseExamples.WithOptionalLesson());
        _progress = Substitute.For<IProgressStore>();
        _attempts = Substitute.For<IQuizAttemptStore>();
        _service = new CourseSummaryService(_catalog, _progress, _attempts);
    }

    [TestCase(true, true, true)]
    [TestCase(true, false, false)]
    [TestCase(false, true, false)]
    [TestCase(false, false, false)]
    public async Task GetAsync_CompletionConditions_RequiresBoth(bool allRequiredComplete,
        bool quizPassed, bool expectedComplete)
    {
        var completed = allRequiredComplete
            ? new[] { "lesson-1", "lesson-2", "lesson-3" }
            : new[] { "lesson-1", "lesson-extra" };
        Arrange(completed, Attempt(quizPassed));

        var result = await _service.GetAsync("learner-a", "course-testing",
                                             CancellationToken.None);

        Assert.That(result.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(result.RequiredCompletedCount, Is.EqualTo(allRequiredComplete ? 3 : 1));
        Assert.That(result.HasPassedQuiz, Is.EqualTo(quizPassed));
        Assert.That(result.IsCompleted, Is.EqualTo(expectedComplete));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task GetAsync_PassedAndFailedAttempts_PreservesSuccessRegardlessOfOrder(
        bool reverse)
    {
        var attempts = new[] { Attempt(true), Attempt(false) };
        if (reverse) Array.Reverse(attempts);
        Arrange(new[] { "lesson-1", "lesson-2", "lesson-3" }, attempts);

        var result = await _service.GetAsync("learner-a", "course-testing",
                                             CancellationToken.None);

        Assert.That(result.HasPassedQuiz, Is.True);
        Assert.That(result.IsCompleted, Is.True);
    }

    [TestCase("learner-b", "course-testing")]
    [TestCase("learner-a", "course-other")]
    public async Task GetAsync_ForeignSuccessfulAttempt_DoesNotCount(string learner,
        string course)
    {
        Arrange(new[] { "lesson-1", "lesson-2", "lesson-3" }, Attempt(true, learner, course));

        var result = await _service.GetAsync("learner-a", "course-testing",
                                             CancellationToken.None);

        Assert.That(result.HasPassedQuiz, Is.False);
        Assert.That(result.IsCompleted, Is.False);
    }

    [Test]
    public async Task GetAsync_NoAttempts_QuizConditionIsFalse()
    {
        Arrange(new[] { "lesson-1", "lesson-2", "lesson-3" });

        var result = await _service.GetAsync("learner-a", "course-testing",
                                             CancellationToken.None);

        Assert.That(result.HasPassedQuiz, Is.False);
        Assert.That(result.IsCompleted, Is.False);
    }

    [Test]
    public async Task GetAsync_MissingProgress_ReportsZeroRequiredCompleted()
    {
        Arrange(Array.Empty<string>(), Attempt(true));
        _progress.LoadAsync("learner-a", "course-testing", CancellationToken.None)
            .Returns(Task.FromResult<StoredProgress?>(null));

        var result = await _service.GetAsync("learner-a", "course-testing",
                                             CancellationToken.None);

        Assert.That(result.RequiredCompletedCount, Is.Zero);
        Assert.That(result.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(result.HasPassedQuiz, Is.True);
        Assert.That(result.IsCompleted, Is.False);
    }

    [TestCase("learner-b", "course-testing")]
    [TestCase("learner-a", "course-other")]
    public void GetAsync_ForeignProgress_RejectsRecord(string learner, string course)
    {
        _progress.LoadAsync("learner-a", "course-testing", CancellationToken.None)
            .Returns(Task.FromResult<StoredProgress?>(new StoredProgress(learner, course,
                new[] { "lesson-1", "lesson-2", "lesson-3" })));

        Assert.That(
            async () => await _service.GetAsync("learner-a", "course-testing",
                                                CancellationToken.None),
            Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public async Task GetAsync_RequestedIdentitiesAndToken_UsesThemAtBothStores()
    {
        using var cancellation = new CancellationTokenSource();
        _progress.LoadAsync("learner-a", "course-testing", cancellation.Token)
            .Returns(Task.FromResult<StoredProgress?>(null));
        _attempts.ListAsync("learner-a", "course-testing", cancellation.Token)
            .Returns(Task.FromResult<IReadOnlyList<QuizAttempt>>(Array.Empty<QuizAttempt>()));

        await _service.GetAsync("learner-a", "course-testing", cancellation.Token);

        _catalog.Received(1).Get("course-testing");
        await _progress.Received(1).LoadAsync("learner-a", "course-testing",
                                              cancellation.Token);
        await _attempts.Received(1).ListAsync("learner-a", "course-testing",
                                              cancellation.Token);
    }

    [Test]
    public async Task GetAsync_OptionalCompletion_PreservesRequiredProgressAndCompletion()
    {
        var completed = new[] { "lesson-1", "lesson-2", "lesson-3" };
        Arrange(completed, Attempt(true));
        var before = await _service.GetAsync("learner-a", "course-testing",
                                             CancellationToken.None);
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);
        foreach (var id in completed) progress.MarkCompleted(id);

        progress.MarkCompleted("lesson-extra");
        Arrange(completed.Append("lesson-extra").ToArray(), Attempt(true));
        var after = await _service.GetAsync("learner-a", "course-testing",
                                            CancellationToken.None);

        Assert.That(progress.OptionalCompletedCount, Is.EqualTo(1));
        Assert.That(after.RequiredCompletedCount, Is.EqualTo(3));
        Assert.That(after.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(after.IsCompleted, Is.True);
        Assert.That(after, Is.EqualTo(before));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void GetAsync_StoreFailure_PropagatesError(bool attemptStoreFails)
    {
        Arrange(new[] { "lesson-1", "lesson-2", "lesson-3" }, Attempt(true));
        var error = new IOException("Storage unavailable");
        if (attemptStoreFails)
            _attempts.ListAsync("learner-a", "course-testing", CancellationToken.None)
                .Returns(Task.FromException<IReadOnlyList<QuizAttempt>>(error));
        else
            _progress.LoadAsync("learner-a", "course-testing", CancellationToken.None)
                .Returns(Task.FromException<StoredProgress?>(error));

        Assert.That(
            async () => await _service.GetAsync("learner-a", "course-testing",
                                                CancellationToken.None),
            Throws.TypeOf<IOException>());
    }

    [TestCase(false)]
    [TestCase(true)]
    public void GetAsync_StoreCancels_PropagatesCancellation(bool attemptStoreCancels)
    {
        using var cancellation = new CancellationTokenSource();
        _progress.LoadAsync("learner-a", "course-testing", cancellation.Token)
            .Returns(_ =>
            {
                if (!attemptStoreCancels)
                {
                    cancellation.Cancel();
                    return Task.FromCanceled<StoredProgress?>(cancellation.Token);
                }
                return Task.FromResult<StoredProgress?>(null);
            });
        _attempts.ListAsync("learner-a", "course-testing", cancellation.Token).Returns(_ =>
        {
            cancellation.Cancel();
            return Task.FromCanceled<IReadOnlyList<QuizAttempt>>(cancellation.Token);
        });

        Assert.That(
            async () => await _service.GetAsync("learner-a", "course-testing",
                                                cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }

    [Test]
    public void GetAsync_AlreadyCanceled_DoesNotReadDependencies()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.That(
            async () => await _service.GetAsync("learner-a", "course-testing",
                                                cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());

        _catalog.DidNotReceiveWithAnyArgs().Get(default!);
        Assert.That(_progress.ReceivedCalls(), Is.Empty);
        Assert.That(_attempts.ReceivedCalls(), Is.Empty);
    }

    [Test]
    public void GetAsync_StoreReturnsAfterCancellation_DoesNotReportCompletion()
    {
        using var cancellation = new CancellationTokenSource();
        _progress.LoadAsync("learner-a", "course-testing", cancellation.Token)
            .Returns(Task.FromResult<StoredProgress?>(new StoredProgress("learner-a",
                "course-testing", new[] { "lesson-1", "lesson-2", "lesson-3" })));
        _attempts.ListAsync("learner-a", "course-testing", cancellation.Token).Returns(_ =>
        {
            cancellation.Cancel();
            return Task.FromResult<IReadOnlyList<QuizAttempt>>(new[] { Attempt(true) });
        });

        Assert.That(
            async () => await _service.GetAsync("learner-a", "course-testing",
                                                cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }

    [TestCase("learner-b", "course-testing", true)]
    [TestCase("learner-a", "course-other", false)]
    public async Task GetAsync_RequestedIdentity_IncludesItInSummary(string learnerId,
        string courseId, bool hasProgress)
    {
        var example = CourseExamples.ReferenceCourse();
        _catalog.Get(courseId).Returns(
            new CourseDefinition(courseId, example.FinalQuiz, example.Lessons));
        _progress.LoadAsync(learnerId, courseId, CancellationToken.None)
            .Returns(Task.FromResult<StoredProgress?>(hasProgress
                ? new StoredProgress(learnerId, courseId, new[] { "lesson-1" })
                : null));
        // A foreign attempt must neither supply identity nor contribute a pass.
        _attempts.ListAsync(learnerId, courseId, CancellationToken.None)
            .Returns(Task.FromResult<IReadOnlyList<QuizAttempt>>(new[] { Attempt(true) }));

        var summary = await _service.GetAsync(learnerId, courseId, CancellationToken.None);

        Assert.That(summary.LearnerId, Is.EqualTo(learnerId));
        Assert.That(summary.CourseId, Is.EqualTo(courseId));
        Assert.That(summary.RequiredCompletedCount, Is.EqualTo(hasProgress ? 1 : 0));
        Assert.That(summary.HasPassedQuiz, Is.False);
        Assert.That(summary.IsCompleted, Is.False);
    }

    private void Arrange(string[] completed, params QuizAttempt[] attempts)
    {
        _progress.LoadAsync("learner-a", "course-testing", CancellationToken.None)
            .Returns(
                Task.FromResult<StoredProgress?>(
                    new StoredProgress("learner-a", "course-testing", completed)));
        _attempts.ListAsync("learner-a", "course-testing", CancellationToken.None)
            .Returns(Task.FromResult<IReadOnlyList<QuizAttempt>>(attempts));
    }

    private static QuizAttempt Attempt(bool passed, string learner = "learner-a",
                                       string course = "course-testing")
    {
        return new QuizAttempt(learner, course,
                               new QuizResult(passed ? 3 : 2, 4, passed,
                                              Array.Empty<QuestionResult>()));
    }
}
