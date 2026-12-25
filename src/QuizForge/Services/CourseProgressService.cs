namespace QuizForge;

public sealed class CourseProgressService
{
    private readonly ICourseCatalog _catalog;
    private readonly IProgressStore _store;

    public CourseProgressService(ICourseCatalog catalog, IProgressStore store)
    {
        _catalog = catalog;
        _store = store;
    }

    public async Task<CourseProgress> MarkCompletedAsync(string learnerId, string courseId,
        string lessonId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var course = _catalog.Get(courseId);
        var stored = await _store.LoadAsync(learnerId, courseId, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        if (stored is not null &&
            (stored.LearnerId != learnerId || stored.CourseId != courseId))
            throw new InvalidOperationException(
                "Progress belongs to a different learner or course.");

        var progress = new CourseProgress(course.Lessons);
        foreach (var completedId in stored?.CompletedLessonIds ?? Array.Empty<string>())
            progress.MarkCompleted(completedId);

        progress.MarkCompleted(lessonId);

        await _store.SaveAsync(new StoredProgress(learnerId, courseId,
            progress.GetCompletedLessonIds()), cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
        return progress;
    }
}
