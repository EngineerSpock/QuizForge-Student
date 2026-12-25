using NSubstitute;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizServiceTests
{
    [Test]
    public async Task SubmitAsync_ValidAnswers_ReturnsAndSavesAttempt()
    {
        // Arrange
        var catalog = Substitute.For<ICourseCatalog>();
        var store = Substitute.For<IQuizAttemptStore>();
        var course = CourseExamples.ReferenceCourse();
        var answers = QuizExamples.ThreeCorrectAnswers();
        var token = CancellationToken.None;

        catalog.Get("course-testing").Returns(course);
        store.SaveAsync(Arg.Any<QuizAttempt>(), token)
            .Returns(Task.CompletedTask);

        var service = new QuizService(catalog, store, new QuizGrader());

        // Act
        var attempt = await service.SubmitAsync("learner-a", "course-testing", answers, token);

        // Assert
        AssertExpectedAttempt(attempt);

        await store.Received(1).SaveAsync(
            Arg.Is<QuizAttempt>(a =>
                a.LearnerId == "learner-a" &&
                a.CourseId == "course-testing" &&
                a.Result.Score == 3 &&
                a.Result.TotalQuestions == 4 &&
                a.Result.Passed),
            token);
    }

    [Test]
    public async Task SubmitAsync_DuplicateAnswer_DoesNotSave()
    {
        // Arrange
        var catalog = Substitute.For<ICourseCatalog>();
        var store = Substitute.For<IQuizAttemptStore>();
        var course = CourseExamples.ReferenceCourse();
        var token = CancellationToken.None;
        var answers = new[]
        {
            new SubmittedAnswer("q1", "B"),
            new SubmittedAnswer("q1", "A")
        };

        catalog.Get("course-testing").Returns(course);
        store.SaveAsync(Arg.Any<QuizAttempt>(), token)
            .Returns(Task.CompletedTask);

        var service = new QuizService(catalog, store, new QuizGrader());

        // Act / Assert
        Assert.ThrowsAsync<ArgumentException>(async () =>
            await service.SubmitAsync("learner-a", "course-testing", answers, token));

        await store.DidNotReceive().SaveAsync(Arg.Any<QuizAttempt>(),
                                              Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task SubmitAsync_PendingSave_WaitsForCompletion()
    {
        // Arrange
        var catalog = Substitute.For<ICourseCatalog>();
        var store = Substitute.For<IQuizAttemptStore>();
        var course = CourseExamples.ReferenceCourse();
        var answers = QuizExamples.ThreeCorrectAnswers();
        var token = CancellationToken.None;

        catalog.Get("course-testing").Returns(course);

        var entered = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        store.SaveAsync(Arg.Any<QuizAttempt>(), token).Returns(_ =>
        {
            entered.TrySetResult(true);
            return release.Task;
        });

        var service = new QuizService(catalog, store, new QuizGrader());

        // Act
        var submission = service.SubmitAsync("learner-a", "course-testing", answers, token);

        try
        {
            // The timeout diagnoses a missing call; task state proves awaiting.
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.That(submission.IsCompleted, Is.False);
        }
        finally
        {
            release.TrySetResult(true);
            await submission.WaitAsync(TimeSpan.FromSeconds(10));
        }
    }

    private static void AssertExpectedAttempt(QuizAttempt attempt)
    {
        Assert.That(attempt.LearnerId, Is.EqualTo("learner-a"));
        Assert.That(attempt.CourseId, Is.EqualTo("course-testing"));
        Assert.That(attempt.Result.Score, Is.EqualTo(3));
        Assert.That(attempt.Result.TotalQuestions, Is.EqualTo(4));
        Assert.That(attempt.Result.Passed, Is.True);
    }

}
