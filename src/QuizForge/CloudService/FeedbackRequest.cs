namespace QuizForge;

public sealed record FeedbackReviewItem(string QuestionId, string CorrectOptionId,
                                        string Explanation);

public sealed record FeedbackRequest(string LearnerId, string CourseId, string QuizId,
                                     int Score, int TotalQuestions, bool Passed,
                                     IReadOnlyList<FeedbackReviewItem> ReviewItems);
