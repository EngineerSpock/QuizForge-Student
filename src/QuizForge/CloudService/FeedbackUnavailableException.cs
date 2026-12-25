namespace QuizForge;

public sealed class FeedbackUnavailableException : Exception
{
    public FeedbackUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
