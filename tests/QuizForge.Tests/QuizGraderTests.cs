using System.Collections.Generic;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizGraderTests
{
    private readonly QuizQuestion[] _questions =
    {
        new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
        new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A"),
        new QuizQuestion("q3", new[] { "A", "B" }, correctOptionId: "B"),
        new QuizQuestion("q4", new[] { "A", "B" }, correctOptionId: "A")
    };

    private readonly QuizGrader _grader = new QuizGrader();

    private List<SubmittedAnswer> _answers = new List<SubmittedAnswer>();

    [SetUp]
    public void SetUp()
    {
        _answers = new List<SubmittedAnswer>
        {
            new SubmittedAnswer("q1", "B"),
            new SubmittedAnswer("q2", "A"),
            new SubmittedAnswer("q3", "B"),
            new SubmittedAnswer("q4", "B")
        };
    }

    [TearDown]
    public void TearDown()
    {
    }

    [TestCase(74, true)]
    [TestCase(75, true)]
    [TestCase(76, false)]
    public void Grade_ThreeCorrectAnswers_ReturnsExpectedPassResult(
        int passingPercentage,
        bool expectedPassed)
    {
        // Act
        var result = _grader.Grade(_questions, _answers.ToArray(), passingPercentage);

        // Assert
        Assert.That(result.Passed, Is.EqualTo(expectedPassed));
    }

    [Test]
    public void Grade_NoAnswers_ReturnsNotPassed()
    {
        // Arrange
        _answers.Clear();

        // Act
        var result = _grader.Grade(_questions, _answers.ToArray(), 75m);

        // Assert
        Assert.That(result.Passed, Is.False);
    }
}
