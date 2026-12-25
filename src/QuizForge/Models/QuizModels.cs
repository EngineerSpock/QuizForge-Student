namespace QuizForge;

public sealed class QuizQuestion
{
    public QuizQuestion(string id, string[] optionIds, string correctOptionId)
    {
        Id = id;
        OptionIds = optionIds;
        CorrectOptionId = correctOptionId;
    }

    public string Id { get; }
    public string[] OptionIds { get; }
    public string CorrectOptionId { get; }
}

public sealed class SubmittedAnswer
{
    public SubmittedAnswer(string questionId, string optionId)
    {
        QuestionId = questionId;
        OptionId = optionId;
    }

    public string QuestionId { get; }
    public string OptionId { get; }
}

public sealed class QuizResult
{
    public QuizResult(int score, int totalQuestions, bool passed,
                      QuestionResult[] questionResults)
    {
        Score = score;
        TotalQuestions = totalQuestions;
        Passed = passed;
        QuestionResults = questionResults;
    }

    public int Score { get; }
    public int TotalQuestions { get; }
    public bool Passed { get; }
    public QuestionResult[] QuestionResults { get; }
}

public sealed class QuestionResult
{
    public QuestionResult(string questionId, bool isCorrect, string? selectedOptionId = null)
    {
        QuestionId = questionId;
        IsCorrect = isCorrect;
        SelectedOptionId = selectedOptionId;
    }

    public string QuestionId { get; }
    public bool IsCorrect { get; }
    public string? SelectedOptionId { get; }
}
