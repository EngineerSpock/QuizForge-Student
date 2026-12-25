namespace QuizForge;

public sealed class CourseSummaryService
{
    private readonly ICourseCatalog _catalog;
    private readonly IProgressStore _progressStore;
    private readonly IQuizAttemptStore _attemptStore;

    public CourseSummaryService(ICourseCatalog catalog, IProgressStore progressStore,
                                IQuizAttemptStore attemptStore)
    {
        _catalog = catalog;
        _progressStore = progressStore;
        _attemptStore = attemptStore;
    }

    public async Task<CourseSummary> GetAsync(string learnerId, string courseId,
                                              CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var course = _catalog.Get(courseId);
        var stored = await _progressStore.LoadAsync(learnerId, courseId, ct);

        if (stored is not null &&
            (stored.LearnerId != learnerId || stored.CourseId != courseId))
            throw new InvalidOperationException(
                "Progress belongs to a different learner or course.");

        var progress = new CourseProgress(course.Lessons);
        foreach (var lessonId in stored?.CompletedLessonIds ?? Array.Empty<string>())
            progress.MarkCompleted(lessonId);

        var attempts = await _attemptStore.ListAsync(learnerId, courseId, ct);

        ct.ThrowIfCancellationRequested();

        bool hasPassedQuiz = attempts.Any(attempt => attempt.LearnerId == learnerId &&
                                                   attempt.CourseId == courseId &&
                                                   attempt.Result.Passed);

        int requiredCompleted = progress.RequiredCompletedCount;
        int requiredTotal = progress.RequiredTotalCount;
        bool isCompleted = requiredCompleted == requiredTotal && hasPassedQuiz;

        return new CourseSummary(learnerId, courseId, requiredCompleted, requiredTotal,
                                 hasPassedQuiz, isCompleted);
    }
}
