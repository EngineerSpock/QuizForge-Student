namespace QuizForge;

public interface IProgressStore
{
    Task SaveAsync(StoredProgress progress, CancellationToken ct);

    Task<StoredProgress?> LoadAsync(string learnerId, string courseId, CancellationToken ct);
}
