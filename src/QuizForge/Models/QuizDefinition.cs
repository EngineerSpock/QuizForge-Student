namespace QuizForge;

public sealed class QuizDefinition
{
    public QuizDefinition(string id, QuizQuestion[] questions, decimal passingPercentage,
                          IReadOnlyDictionary<string, string>? explanations = null)
    {
        Id = id;
        Questions = questions;
        PassingPercentage = passingPercentage;
        Explanations = explanations ?? new Dictionary<string, string>();
    }

    public string Id { get; }
    public QuizQuestion[] Questions { get; }
    public decimal PassingPercentage { get; }
    public IReadOnlyDictionary<string, string> Explanations { get; }
}
