namespace QuizForge;

public sealed class QuizService
{
    private readonly ICourseCatalog _catalog;
    private readonly IQuizAttemptStore _store;
    private readonly QuizGrader _grader;

    public QuizService(ICourseCatalog catalog, IQuizAttemptStore store, QuizGrader grader)
    {
        _catalog = catalog;
        _store = store;
        _grader = grader;
    }

    public async Task<QuizAttempt> SubmitAsync(string learnerId, string courseId,
                                               SubmittedAnswer[] answers, CancellationToken ct)
    {
        var course = _catalog.Get(courseId);
        var quiz = course.FinalQuiz;

        var result = _grader.Grade(quiz.Questions, answers, quiz.PassingPercentage);

        var attempt = new QuizAttempt(learnerId, courseId, result);

        await _store.SaveAsync(attempt, ct);
        return attempt;
    }
}
