using System.Linq;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizGraderQuestionResultsTests
{
    [Test]
    public void Grade_MixedAnswers_ReportsResultForEachQuestion()
    {
        // Arrange
        var questions = new[]
        {
            new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A"),
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B")
        };

        var answers = new[]
        {
            new SubmittedAnswer("q2", "B"),
            new SubmittedAnswer("q1", "B")
        };

        var expected = new[] { ("q1", true), ("q2", false) };
        var grader = new QuizGrader();

        // Act
        var result = grader.Grade(questions, answers, 75m);

        // Assert
        var actual = result.QuestionResults
            .Select(item => (item.QuestionId, item.IsCorrect))
            .ToArray();

        Assert.That(actual, Is.EquivalentTo(expected));
    }

    [Test]
    public void Grade_MixedSubmission_RetainsSelectedOptions()
    {
        var answers = new[]
        {
            new SubmittedAnswer("q1", "B"),
            new SubmittedAnswer("q2", "B")
        };

        var result = new QuizGrader().Grade(QuizExamples.FourQuestions(), answers, 75m);

        Assert.That(result.QuestionResults.Select(item =>
            (item.QuestionId, item.SelectedOptionId)), Is.EquivalentTo(new[]
        {
            ("q1", (string?)"B"), ("q2", (string?)"B"),
            ("q3", (string?)null), ("q4", (string?)null)
        }));
    }
}
