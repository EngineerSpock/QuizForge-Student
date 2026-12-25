namespace QuizForge;

public interface IQuizAttemptStore
{
    Task SaveAsync(QuizAttempt attempt, CancellationToken ct);
}
