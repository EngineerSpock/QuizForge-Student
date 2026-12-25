using NSubstitute;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class CourseProgressServiceTests
{
    private ICourseCatalog _catalog = null!;
    private IProgressStore _store = null!;
    private CourseProgressService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _catalog = Substitute.For<ICourseCatalog>();
        _catalog.Get("course-testing").Returns(CourseExamples.WithOptionalLesson());
        _store = Substitute.For<IProgressStore>();
        _store.LoadAsync("learner-a", "course-testing", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<StoredProgress?>(null));
        _store.SaveAsync(Arg.Any<StoredProgress>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        _service = new CourseProgressService(_catalog, _store);
    }

    [Test]
    public async Task MarkCompletedAsync_NoProgress_SavesFirstLessonWithRequestedIdentity()
    {
        using var cancellation = new CancellationTokenSource();

        var progress = await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-1", cancellation.Token);

        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(1));
        Assert.That(progress.RequiredTotalCount, Is.EqualTo(3));
        await _store.Received(1).LoadAsync("learner-a", "course-testing", cancellation.Token);
        await _store.Received(1).SaveAsync(Arg.Is<StoredProgress>(record =>
            record.LearnerId == "learner-a" && record.CourseId == "course-testing" &&
            record.CompletedLessonIds.SequenceEqual(new[] { "lesson-1" })), cancellation.Token);
    }

    [Test]
    public async Task
        MarkCompletedAsync_ExistingProgress_PreservesEarlierAndOptionalCompletion()
    {
        GivenProgress("learner-a", "course-testing", "lesson-1", "lesson-extra");
        StoredProgress? saved = null;
        _store.SaveAsync(Arg.Any<StoredProgress>(), CancellationToken.None)
            .Returns(call =>
            {
                saved = call.Arg<StoredProgress>();
                return Task.CompletedTask;
            });

        var progress = await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-2", CancellationToken.None);

        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(2));
        Assert.That(progress.OptionalCompletedCount, Is.EqualTo(1));
        Assert.That(saved, Is.Not.Null);
        Assert.That(saved!.CompletedLessonIds,
                    Is.EquivalentTo(new[] { "lesson-1", "lesson-2", "lesson-extra" }));
    }

    [Test]
    public async Task MarkCompletedAsync_AlreadyCompleted_PersistsOneOccurrence()
    {
        GivenProgress("learner-a", "course-testing", "lesson-1");

        var progress = await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-1", CancellationToken.None);

        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(1));
        await _store.Received(1).SaveAsync(Arg.Is<StoredProgress>(record =>
            record.CompletedLessonIds.SequenceEqual(new[] { "lesson-1" })),
            CancellationToken.None);
    }

    [Test]
    public async Task MarkCompletedAsync_UnknownLesson_DoesNotSave()
    {
        GivenProgress("learner-a", "course-testing", "lesson-1");

        Assert.That(async () => await _service.MarkCompletedAsync("learner-a", "course-testing",
            "foreign", CancellationToken.None), Throws.ArgumentException);

        await _store.DidNotReceive().SaveAsync(Arg.Any<StoredProgress>(),
                                               Arg.Any<CancellationToken>());
    }

    [TestCase("learner-b", "course-testing")]
    [TestCase("learner-a", "course-other")]
    public async Task MarkCompletedAsync_ForeignProgress_RejectsWithoutSaving(string learner,
        string course)
    {
        GivenProgress(learner, course, "lesson-1");

        Assert.That(async () => await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-2", CancellationToken.None),
            Throws.TypeOf<InvalidOperationException>());

        await _store.DidNotReceive().SaveAsync(Arg.Any<StoredProgress>(),
                                               Arg.Any<CancellationToken>());
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task MarkCompletedAsync_StoreFailure_PropagatesError(bool saveFails)
    {
        if (saveFails)
            _store.SaveAsync(Arg.Any<StoredProgress>(), CancellationToken.None)
                .Returns(Task.FromException(new IOException("Save failed")));
        else
            _store.LoadAsync("learner-a", "course-testing", CancellationToken.None)
                .Returns(Task.FromException<StoredProgress?>(new IOException("Read failed")));

        Assert.That(async () => await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-1", CancellationToken.None), Throws.TypeOf<IOException>());

        if (!saveFails)
            await _store.DidNotReceive().SaveAsync(Arg.Any<StoredProgress>(),
                Arg.Any<CancellationToken>());
    }

    [TestCase(false)]
    [TestCase(true)]
    public void MarkCompletedAsync_StoreCancels_PropagatesCancellation(bool duringSave)
    {
        using var cancellation = new CancellationTokenSource();
        if (duringSave)
            _store.SaveAsync(Arg.Any<StoredProgress>(), cancellation.Token).Returns(_ =>
            {
                cancellation.Cancel();
                return Task.FromCanceled(cancellation.Token);
            });
        else
            _store.LoadAsync("learner-a", "course-testing", cancellation.Token).Returns(_ =>
            {
                cancellation.Cancel();
                return Task.FromCanceled<StoredProgress?>(cancellation.Token);
            });

        Assert.That(async () => await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-1", cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }

    [Test]
    public async Task MarkCompletedAsync_PendingSave_WaitsBeforeReturningProgress()
    {
        var entered = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        _store.SaveAsync(Arg.Any<StoredProgress>(), CancellationToken.None).Returns(_ =>
        {
            entered.SetResult(true);
            return release.Task;
        });

        var operation = _service.MarkCompletedAsync("learner-a", "course-testing", "lesson-1",
            CancellationToken.None);
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.That(operation.IsCompleted, Is.False);
        }
        finally
        {
            release.TrySetResult(true);
            await operation.WaitAsync(TimeSpan.FromSeconds(10));
        }
    }

    [Test]
    public void MarkCompletedAsync_AlreadyCanceled_DoesNotReadOrSave()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.That(async () => await _service.MarkCompletedAsync("learner-a", "course-testing",
            "lesson-1", cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());

        Assert.That(_store.ReceivedCalls(), Is.Empty);
        _catalog.DidNotReceiveWithAnyArgs().Get(default!);
    }

    private void GivenProgress(string learner, string course, params string[] completed)
    {
        _store.LoadAsync("learner-a", "course-testing", CancellationToken.None)
            .Returns(
                Task.FromResult<StoredProgress?>(
                    new StoredProgress(learner, course, completed)));
    }
}
