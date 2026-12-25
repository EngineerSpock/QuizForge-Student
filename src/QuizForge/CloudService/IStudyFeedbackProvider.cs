namespace QuizForge;

public interface IStudyFeedbackProvider
{
    Task<string?> GenerateAsync(FeedbackRequest request, CancellationToken cancellationToken);
}
