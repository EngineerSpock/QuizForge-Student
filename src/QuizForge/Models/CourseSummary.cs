namespace QuizForge;

public sealed record CourseSummary(string LearnerId, string CourseId,
                                   int RequiredCompletedCount, int RequiredTotalCount,
                                   bool HasPassedQuiz, bool IsCompleted);
