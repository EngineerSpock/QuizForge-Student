using NSubstitute;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class StudyFeedbackServiceTests
{
    [Test]
    public async Task GetAsync_ProviderReturnsText_ReturnsText()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        var token = CancellationToken.None;
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), token)
            .Returns(Task.FromResult<string?>("Review the omitted questions."));

        var text = await service.GetAsync(attempt, token);

        Assert.That(text, Is.EqualTo("Review the omitted questions."));
    }

    [Test]
    public async Task GetAsync_KnownAttempt_SendsGradeAndReviewItems()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        using var cancellation = new CancellationTokenSource();
        FeedbackRequest? request = null;
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), cancellation.Token)
            .Returns(call =>
            {
                request = call.Arg<FeedbackRequest>();
                return Task.FromResult<string?>("Feedback");
            });

        await service.GetAsync(attempt, cancellation.Token);

        Assert.That(request, Is.Not.Null);
        Assert.That(request!.LearnerId, Is.EqualTo("learner-a"));
        Assert.That(request.CourseId, Is.EqualTo("course-testing"));
        Assert.That(request.QuizId, Is.EqualTo("quiz-testing-final"));
        Assert.That(request.Score, Is.EqualTo(2));
        Assert.That(request.TotalQuestions, Is.EqualTo(4));
        Assert.That(request.Passed, Is.False);
        Assert.That(request.ReviewItems, Is.EquivalentTo(new[]
        {
            new FeedbackReviewItem("q3", "B", "The correct option for q3 is B."),
            new FeedbackReviewItem("q4", "A", "The correct option for q4 is A.")
        }));
    }

    [Test]
    public async Task GetAsync_KnownAttempt_PreservesGrade()
    {
        var (service, provider, attempt) = FeedbackExamples.Create();
        provider.GenerateAsync(Arg.Any<FeedbackRequest>(), CancellationToken.None)
            .Returns(Task.FromResult<string?>("Feedback"));

        await service.GetAsync(attempt, CancellationToken.None);

        Assert.That(attempt.Result.Score, Is.EqualTo(2));
        Assert.That(attempt.Result.TotalQuestions, Is.EqualTo(4));
        Assert.That(attempt.Result.Passed, Is.False);
        Assert.That(attempt.Result.QuestionResults.Select(r => (r.QuestionId, r.IsCorrect)),
                    Is.EquivalentTo(
                        new[] { ("q1", true), ("q2", true), ("q3", false), ("q4", false) }));
    }
}

internal static class FeedbackExamples
{
    public static (StudyFeedbackService Service, IStudyFeedbackProvider Provider,
                   QuizAttempt Attempt) Create()
    {
        var course = CourseExamples.ReferenceCourse();
        var catalog = Substitute.For<ICourseCatalog>();
        catalog.Get("course-testing").Returns(course);
        var provider = Substitute.For<IStudyFeedbackProvider>();
        var result = new QuizGrader().Grade(course.FinalQuiz.Questions,
            new[] { new SubmittedAnswer("q1", "B"), new SubmittedAnswer("q2", "A") }, 75m);
        return (new StudyFeedbackService(catalog, provider), provider,
            new QuizAttempt("learner-a", "course-testing", result));
    }
}
