namespace QuizForge;

public sealed class CourseDefinition
{
    public CourseDefinition(string id, QuizDefinition finalQuiz, Lesson[]? lessons = null)
    {
        Id = id;
        FinalQuiz = finalQuiz;
        Lessons = lessons ?? Array.Empty<Lesson>();
    }

    public string Id { get; }
    public QuizDefinition FinalQuiz { get; }
    public Lesson[] Lessons { get; }
}
