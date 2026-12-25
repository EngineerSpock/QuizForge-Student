namespace QuizForge;

public sealed class QuizAttempt
{
    public QuizAttempt(string learnerId, string courseId, QuizResult result)
    {
        LearnerId = learnerId;
        CourseId = courseId;
        Result = result;
    }

    public string LearnerId { get; }
    public string CourseId { get; }
    public QuizResult Result { get; }
}
