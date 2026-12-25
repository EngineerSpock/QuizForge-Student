using QuizForge;

namespace QuizForge.Tests;

public static class QuizExamples
{
    public static QuizDefinition ReferenceQuiz()
    {
        return new QuizDefinition("quiz-testing-final", FourQuestions(), 75m,
            new Dictionary<string, string>
            {
                ["q1"] = "The correct option for q1 is B.",
                ["q2"] = "The correct option for q2 is A.",
                ["q3"] = "The correct option for q3 is B.",
                ["q4"] = "The correct option for q4 is A."
            });
    }

    public static QuizQuestion[] FourQuestions()
    {
        return new[]
        {
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A"),
            new QuizQuestion("q3", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q4", new[] { "A", "B" }, correctOptionId: "A")
        };
    }

    public static SubmittedAnswer[] ThreeCorrectAnswers()
    {
        return new[]
        {
            new SubmittedAnswer("q1", "B"),
            new SubmittedAnswer("q2", "A"),
            new SubmittedAnswer("q3", "B"),
            new SubmittedAnswer("q4", "B")
        };
    }
}
