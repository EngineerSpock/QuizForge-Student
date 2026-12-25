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

    public async Task<IReadOnlyList<QuizAttempt>> ListAsync(string learnerId, string courseId,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        string[] lines;
        try
        {
            lines = await File.ReadAllLinesAsync(_filePath, ct);
        }
        catch (FileNotFoundException)
        {
            return Array.Empty<QuizAttempt>();
        }

        var attempts = new List<QuizAttempt>();
        foreach (var line in lines)
        {
            ct.ThrowIfCancellationRequested();
            var attempt = JsonSerializer.Deserialize<QuizAttempt>(line)
                          ?? throw new JsonException("Expected a quiz attempt.");

            if (attempt.LearnerId == learnerId && attempt.CourseId == courseId)
                attempts.Add(attempt);
        }
        return attempts;
    }
}
