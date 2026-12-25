namespace QuizForge;

public interface IQuizAttemptStore
{
    Task SaveAsync(QuizAttempt attempt, CancellationToken ct);

    Task<IReadOnlyList<QuizAttempt>> ListAsync(string learnerId, string courseId,
                                               CancellationToken ct);
}
