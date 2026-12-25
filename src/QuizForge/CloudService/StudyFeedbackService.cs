namespace QuizForge;

public sealed class StudyFeedbackService
{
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

        var reviewItems = attempt.Result.QuestionResults
            .Where(result => !result.IsCorrect)
            .Select(result => new FeedbackReviewItem(result.QuestionId,
                questions[result.QuestionId].CorrectOptionId,
                quiz.Explanations[result.QuestionId]))
            .ToArray();

        var request = new FeedbackRequest(attempt.LearnerId, attempt.CourseId, quiz.Id,
                                          attempt.Result.Score, attempt.Result.TotalQuestions,
                                          attempt.Result.Passed, Array.AsReadOnly(reviewItems));
        try
        {
            var text = await _provider.GenerateAsync(request, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }
        catch (FeedbackUnavailableException)
        {
            cancellationToken.ThrowIfCancellationRequested();
        }

        return reviewItems.Length == 0
            ? "All questions were answered correctly."
            : string.Join(Environment.NewLine,
                          reviewItems.Select(item => $"{item.QuestionId}: {item.Explanation}"));
    }
}
