namespace QuizForge;

public sealed record FeedbackReviewItem(string QuestionId, string CorrectOptionId,
                                        string Explanation, string? SelectedOptionId = null);

public sealed record FeedbackRequest(string LearnerId, string CourseId, string QuizId,
                                     int Score, int TotalQuestions, bool Passed,
                                     IReadOnlyList<FeedbackReviewItem> ReviewItems,
                                     int IncorrectCount = 0, int UnansweredCount = 0);
