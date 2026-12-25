namespace QuizForge;

public sealed class CourseDefinition
{
    public CourseDefinition(string id, QuizDefinition finalQuiz)
    {
        Id = id;
        FinalQuiz = finalQuiz;
    }

    public string Id { get; }
    public QuizDefinition FinalQuiz { get; }
}
