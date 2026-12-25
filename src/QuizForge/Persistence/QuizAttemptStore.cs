using System.Text.Json;

namespace QuizForge;

public sealed class QuizAttemptStore : IQuizAttemptStore
{
    private readonly string _filePath;

    public QuizAttemptStore(string filePath)
    {
        _filePath = filePath;
    }

    public Task SaveAsync(QuizAttempt attempt, CancellationToken ct)
    {
        var line = JsonSerializer.Serialize(attempt) + Environment.NewLine;
        return File.AppendAllTextAsync(_filePath, line, ct);
    }
}
