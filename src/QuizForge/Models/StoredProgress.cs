namespace QuizForge;

public sealed record StoredProgress(string LearnerId, string CourseId,
                                    string[] CompletedLessonIds);
