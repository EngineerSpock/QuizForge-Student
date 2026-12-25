using System.Linq;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizGraderScoringTests
{
    [Test]
    public void Grade_WrongAnswer_AwardsNoPoint()
    {
        // Arrange
        var questions = new[]
        {
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B")
        };
        var answers = new[] { new SubmittedAnswer("q1", "A") };
        var grader = new QuizGrader();

        // Act
        var result = grader.Grade(questions, answers, 75m);

        // Assert
        Assert.That(result.Score, Is.EqualTo(0));
        Assert.That(result.Passed, Is.False);
    }

    [Test]
    public void Grade_OmittedAnswer_IsReportedIncorrect()
    {
        // Arrange
        var questions = new[]
        {
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A")
        };
        var answers = new[] { new SubmittedAnswer("q1", "B") };
        var expected = new[] { ("q1", true), ("q2", false) };
        var grader = new QuizGrader();

        // Act
        var result = grader.Grade(questions, answers, 75m);

        // Assert
        Assert.That(result.Score, Is.EqualTo(1));
        var actual = result.QuestionResults
            .Select(item => (item.QuestionId, item.IsCorrect))
            .ToArray();
        Assert.That(actual, Is.EquivalentTo(expected));
    }
}
