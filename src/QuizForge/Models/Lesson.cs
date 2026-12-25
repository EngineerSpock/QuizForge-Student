namespace QuizForge;

public sealed class Lesson
{
    public Lesson(string id, bool isRequired)
    {
        Id = id;
        IsRequired = isRequired;
    }

    public string Id { get; }
    public bool IsRequired { get; }
}
