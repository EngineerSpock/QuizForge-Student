using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace QuizForge;

public sealed class StudyFeedbackService
{
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

    private readonly ICourseCatalog _catalog;
    private readonly IStudyFeedbackProvider _provider;

    public StudyFeedbackService(ICourseCatalog catalog, IStudyFeedbackProvider provider)
    {
        _catalog = catalog;
        _provider = provider;
    }

    public async Task<string> GetAsync(QuizAttempt attempt, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var quiz = _catalog.Get(attempt.CourseId).FinalQuiz;

        var questions = quiz.Questions.ToDictionary(question => question.Id);

        var reviewResults = attempt.Result.QuestionResults
            .Where(result => !result.IsCorrect)
            .ToArray();
        var incorrectCount = reviewResults.Count(result => result.SelectedOptionId != null);
        var unansweredCount = reviewResults.Count(result => result.SelectedOptionId == null);

        var reviewItems = reviewResults
            .Select(result => new FeedbackReviewItem(result.QuestionId,
                questions[result.QuestionId].CorrectOptionId,
                quiz.Explanations[result.QuestionId], result.SelectedOptionId))
            .ToArray();

        var request = new FeedbackRequest(attempt.LearnerId, attempt.CourseId, quiz.Id,
                                          attempt.Result.Score, attempt.Result.TotalQuestions,
                                          attempt.Result.Passed, Array.AsReadOnly(reviewItems),
                                          incorrectCount, unansweredCount);
        for (var attemptNumber = 0; attemptNumber < 2; attemptNumber++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var deadline =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            deadline.CancelAfter(DefaultTimeout);

            try
            {
                var text = await _provider.GenerateAsync(request, deadline.Token);

                cancellationToken.ThrowIfCancellationRequested();

                if (deadline.IsCancellationRequested)
                    break;

                if (!string.IsNullOrWhiteSpace(text))
                    return text;

                break;
            }
            catch (FeedbackUnavailableException)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (deadline.IsCancellationRequested)
                    break;
            }
            catch (OperationCanceledException) when (
                !cancellationToken.IsCancellationRequested &&
                deadline.IsCancellationRequested)
            {
                break;
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        return reviewItems.Length == 0
            ? "All questions were answered correctly."
            : string.Join(Environment.NewLine,
                          reviewItems.Select(item => $"{item.QuestionId}: {item.Explanation}"));
    }
}
