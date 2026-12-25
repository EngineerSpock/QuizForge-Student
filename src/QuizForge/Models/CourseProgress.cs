namespace QuizForge;

public sealed class CourseProgress
{
    private readonly Lesson[] _lessons;
    private readonly HashSet<string> _completed = new();

    public CourseProgress(Lesson[] lessons) => _lessons = lessons;

    public int TotalCount => _lessons.Length;
    public int CompletedCount => _completed.Count;

    public string[] GetRemainingRequiredLessonIds() =>
        _lessons
            .Where(lesson => lesson.IsRequired && !_completed.Contains(lesson.Id))
            .Select(lesson => lesson.Id)
            .ToArray();

    public void MarkCompleted(string lessonId)
    {
        if (!_lessons.Any(lesson => lesson.Id == lessonId))
            throw new ArgumentException("Unknown lesson.", nameof(lessonId));

        _completed.Add(lessonId);
    }

    public int OptionalCompletedCount =>
            _lessons.Count(lesson => !lesson.IsRequired && _completed.Contains(lesson.Id));
    public int RequiredTotalCount => _lessons.Count(lesson => lesson.IsRequired);
    public int RequiredCompletedCount =>
            _lessons.Count(lesson => lesson.IsRequired && _completed.Contains(lesson.Id));
}
