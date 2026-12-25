using System.Text.Json;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

[Category("Integration")]
public class StorageAdapterTests
{
    private string _directory = null!;
    private string PathFor(string name) => Path.Combine(_directory, name);

    [SetUp]
    public void SetUp() =>
        _directory = Directory.CreateTempSubdirectory("quizforge-tests-").FullName;

    [TearDown]
    public void TearDown() => Directory.Delete(_directory, recursive: true);

    [Test]
    public async Task
        Progress_SaveThenReload_ReplacesMatchingRecordAndPreservesOtherIdentities()
    {
        var path = PathFor("progress.json");
        var store = new ProgressStore(path);
        await store.SaveAsync(
            new StoredProgress("learner-a", "course-testing", new[] { "lesson-1" }),
            CancellationToken.None);
        await store.SaveAsync(
            new StoredProgress("learner-b", "course-testing", new[] { "lesson-2" }),
            CancellationToken.None);
        await store.SaveAsync(
            new StoredProgress("learner-a", "course-other", new[] { "lesson-3" }),
            CancellationToken.None);
        await store.SaveAsync(
            new StoredProgress("learner-a", "course-testing",
                               new[] { "lesson-1", "lesson-extra" }),
            CancellationToken.None);

        var reloaded = new ProgressStore(path);
        Assert.That((await reloaded.LoadAsync("learner-a", "course-testing",
                                            CancellationToken.None))!.CompletedLessonIds,
                    Is.EquivalentTo(new[] { "lesson-1", "lesson-extra" }));
        Assert.That((await reloaded.LoadAsync("learner-b", "course-testing",
                                            CancellationToken.None))!.CompletedLessonIds,
                    Is.EqualTo(new[] { "lesson-2" }));
        Assert.That((await reloaded.LoadAsync("learner-a", "course-other",
                                            CancellationToken.None))!.CompletedLessonIds,
                    Is.EqualTo(new[] { "lesson-3" }));
    }

    [Test]
    public async Task Progress_SaveIntoMalformedFile_RejectsWithoutOverwritingIt()
    {
        var path = PathFor("progress.json");
        await File.WriteAllTextAsync(path, "not JSON");

        Assert.That(async () => await new ProgressStore(path).SaveAsync(
            new StoredProgress("learner-a", "course-testing", new[] { "lesson-1" }),
            CancellationToken.None),
            Throws.InstanceOf<JsonException>());

        Assert.That(await File.ReadAllTextAsync(path), Is.EqualTo("not JSON"));
    }

    [Test]
    public async Task Progress_CanceledSave_PreservesExistingData()
    {
        var path = PathFor("progress.json");
        var store = new ProgressStore(path);
        await store.SaveAsync(
            new StoredProgress("learner-a", "course-testing", new[] { "lesson-1" }),
            CancellationToken.None);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.That(async () => await store.SaveAsync(
            new StoredProgress("learner-a", "course-testing", new[] { "lesson-2" }),
            cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());

        Assert.That((await store.LoadAsync("learner-a", "course-testing",
                                            CancellationToken.None))!.CompletedLessonIds,
                    Is.EqualTo(new[] { "lesson-1" }));
    }

    [Test]
    public async Task CompletionWorkflow_ReloadsSavedProgressIntoCourseSummary()
    {
        var course = CourseExamples.WithOptionalLesson();
        var catalog = new CourseCatalog(new[] { course });
        var progressPath = PathFor("progress.json");
        var attemptsPath = PathFor("attempts.jsonl");
        var submissions = new QuizService(catalog, new QuizAttemptStore(attemptsPath),
                                          new QuizGrader());
        await submissions.SubmitAsync("learner-a", course.Id,
                                      QuizExamples.ThreeCorrectAnswers(),
                                      CancellationToken.None);

        foreach (var id in new[] { "lesson-1", "lesson-1", "lesson-extra", "lesson-2" })
            await new CourseProgressService(catalog, new ProgressStore(progressPath))
                .MarkCompletedAsync("learner-a", course.Id, id, CancellationToken.None);
        var summaries = new CourseSummaryService(catalog, new ProgressStore(progressPath),
            new QuizAttemptStore(attemptsPath));
        var before = await summaries.GetAsync("learner-a", course.Id, CancellationToken.None);
        Assert.That(before.RequiredCompletedCount, Is.EqualTo(2));
        Assert.That(before.HasPassedQuiz, Is.True);
        Assert.That(before.IsCompleted, Is.False);
        Assert.That(async () => await new CourseProgressService(catalog,
            new ProgressStore(progressPath))
            .MarkCompletedAsync("learner-a", course.Id, "foreign", CancellationToken.None),
            Throws.ArgumentException);
        Assert.That(await summaries.GetAsync("learner-a", course.Id, CancellationToken.None),
                    Is.EqualTo(before));

        await new CourseProgressService(catalog, new ProgressStore(progressPath))
            .MarkCompletedAsync("learner-a", course.Id, "lesson-3", CancellationToken.None);
        var after = await summaries.GetAsync("learner-a", course.Id, CancellationToken.None);

        Assert.That(after.LearnerId, Is.EqualTo("learner-a"));
        Assert.That(after.CourseId, Is.EqualTo(course.Id));
        Assert.That(after.RequiredCompletedCount, Is.EqualTo(3));
        Assert.That(after.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(after.IsCompleted, Is.True);
        Assert.That(
            (await new ProgressStore(progressPath).LoadAsync("learner-a", course.Id,
                CancellationToken.None))!.CompletedLessonIds,
            Is.EquivalentTo(new[] { "lesson-1", "lesson-2", "lesson-3", "lesson-extra" }));
    }

    [Test]
    public async Task Attempts_SaveThenReload_PreservesResultsAndFiltersBothIds()
    {
        var path = PathFor("attempts.jsonl");
        var store = new QuizAttemptStore(path);
        var result = new QuizResult(3, 4, true, new[] { new QuestionResult("q4", false) });
        await store.SaveAsync(new QuizAttempt("learner-a", "course-testing", result),
                              CancellationToken.None);
        await store.SaveAsync(new QuizAttempt("learner-b", "course-testing", result),
                              CancellationToken.None);
        await store.SaveAsync(new QuizAttempt("learner-a", "course-other", result),
                              CancellationToken.None);

        var attempts = await new QuizAttemptStore(path).ListAsync("learner-a", "course-testing",
            CancellationToken.None);

        Assert.That(attempts, Has.Count.EqualTo(1));
        Assert.That(attempts[0].LearnerId, Is.EqualTo("learner-a"));
        Assert.That(attempts[0].CourseId, Is.EqualTo("course-testing"));
        Assert.That(attempts[0].Result.Score, Is.EqualTo(3));
        Assert.That(attempts[0].Result.TotalQuestions, Is.EqualTo(4));
        Assert.That(attempts[0].Result.Passed, Is.True);
        Assert.That(attempts[0].Result.QuestionResults.Select(r => (r.QuestionId, r.IsCorrect)),
                    Is.EqualTo(new[] { ("q4", false) }));
    }

    [Test]
    public async Task Progress_LoadPreparedRecords_FiltersBothIds()
    {
        var path = PathFor("progress.json");
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(new[]
        {
            new StoredProgress("learner-b", "course-testing", new[] { "lesson-1", "lesson-2" }),
            new StoredProgress("learner-a", "course-other", new[] { "lesson-3" }),
            new StoredProgress("learner-a", "course-testing", new[] { "lesson-1" })
        }));

        var result = await new ProgressStore(path).LoadAsync("learner-a", "course-testing",
            CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.CompletedLessonIds, Is.EqualTo(new[] { "lesson-1" }));
    }

    [Test]
    public async Task Read_MissingFiles_ReturnsNoSavedData()
    {
        Assert.That(await new ProgressStore(PathFor("missing.json"))
            .LoadAsync("learner-a", "course-testing", CancellationToken.None), Is.Null);
        Assert.That(await new QuizAttemptStore(PathFor("missing.jsonl"))
            .ListAsync("learner-a", "course-testing", CancellationToken.None), Is.Empty);
    }

    [Test]
    public async Task Read_MalformedFiles_PropagatesJsonFailure()
    {
        var path = PathFor("broken.json");
        await File.WriteAllTextAsync(path, "not JSON");

        Assert.That(async () => await new ProgressStore(path)
            .LoadAsync("learner-a", "course-testing", CancellationToken.None),
            Throws.InstanceOf<JsonException>());
        Assert.That(async () => await new QuizAttemptStore(path)
            .ListAsync("learner-a", "course-testing", CancellationToken.None),
            Throws.InstanceOf<JsonException>());
    }

    [Test]
    public void Read_CanceledWithMissingFiles_PreservesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.That(async () => await new ProgressStore(PathFor("missing.json"))
            .LoadAsync("learner-a", "course-testing", cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());
        Assert.That(async () => await new QuizAttemptStore(PathFor("missing.jsonl"))
            .ListAsync("learner-a", "course-testing", cancellation.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }
}
