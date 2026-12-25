namespace QuizForge;

public sealed class CourseProgress
{
    private readonly Dictionary<string, Lesson> _lessons;
    private readonly HashSet<string> _required;
    private readonly HashSet<string> _completed = new();

    public CourseProgress(Lesson[] lessons)
    {
        _lessons = lessons.ToDictionary(lesson => lesson.Id);
        _required = lessons.Where(lesson => lesson.IsRequired)
                           .Select(lesson => lesson.Id).ToHashSet();
    }

    public int RequiredTotalCount => _required.Count;
    public int RequiredCompletedCount => _completed.Count(_required.Contains);
    public int OptionalCompletedCount => _completed.Count - RequiredCompletedCount;

    public void MarkCompleted(string lessonId)
    {
        if (!_lessons.ContainsKey(lessonId))
            throw new ArgumentException("Unknown lesson.", nameof(lessonId));

        _completed.Add(lessonId);
    }

    public string[] GetRemainingRequiredLessonIds()
    {
        return _required.Where(id => !_completed.Contains(id)).ToArray();
    }

    public string[] GetCompletedLessonIds()
    {
        return _completed.ToArray();
    }
}
