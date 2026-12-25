using System;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizGraderBoundaryTests
{
    private static QuizQuestion[] CreateQuestions()
    {
        return new[]
        {
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A"),
            new QuizQuestion("q3", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q4", new[] { "A", "B" }, correctOptionId: "A")
        };
    }

    public static TestCaseData[] PassingCases()
    {
        return new[]
        {
            new TestCaseData(new[] { "B", "A", "A", "B" }, 75m, 2, false)
                .SetName("Grade_BelowThreshold"),
            new TestCaseData(new[] { "B", "A", "B", "B" }, 75m, 3, true)
                .SetName("Grade_AtThreshold"),
            new TestCaseData(new[] { "B", "A", "B", "A" }, 75m, 4, true)
                .SetName("Grade_AboveThreshold"),
            new TestCaseData(new[] { "A", "B", "A", "B" }, 0m, 0, true)
                .SetName("Grade_ZeroThresholdAcceptsZeroScore"),
            new TestCaseData(new[] { "B", "A", "B", "A" }, 100m, 4, true)
                .SetName("Grade_PerfectScoreAt100Percent"),
            new TestCaseData(new[] { "B", "A", "B", "B" }, 100m, 3, false)
                .SetName("Grade_ImperfectScoreAt100Percent"),
            new TestCaseData(new[] { "B", "A", "B", "B" }, 76m, 3, false)
                .SetName("Grade_RaisedThresholdRejects75Percent"),
        };
    }

    [TestCaseSource(nameof(PassingCases))]
    public void Grade_ValidAnswers_ReturnsExpectedResult(
        string[] selectedOptions,
        decimal passingPercentage,
        int expectedScore,
        bool expectedPassed)
    {
        // Arrange
        var questions = CreateQuestions();
        var answers = new[]
        {
            new SubmittedAnswer("q1", selectedOptions[0]),
            new SubmittedAnswer("q2", selectedOptions[1]),
            new SubmittedAnswer("q3", selectedOptions[2]),
            new SubmittedAnswer("q4", selectedOptions[3])
        };
        var grader = new QuizGrader();

        // Act
        var result = grader.Grade(questions, answers, passingPercentage);

        // Assert
        Assert.That(result.Score, Is.EqualTo(expectedScore));
        Assert.That(result.Passed, Is.EqualTo(expectedPassed));
    }

    public static TestCaseData[] InvalidThresholdCases()
    {
        return new[]
        {
            new TestCaseData(-1m).SetName("Grade_NegativeThresholdRejected"),
            new TestCaseData(101m).SetName("Grade_ThresholdAbove100Rejected")
        };
    }

    [TestCaseSource(nameof(InvalidThresholdCases))]
    public void Grade_InvalidThreshold_ThrowsArgumentOutOfRangeException(
        decimal passingPercentage)
    {
        // Arrange
        var questions = CreateQuestions();
        var answers = Array.Empty<SubmittedAnswer>();
        var grader = new QuizGrader();

        // Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => grader.Grade(questions, answers, passingPercentage));
    }

    [Test]
    public void Grade_TwoOfThreeAt67Percent_DoesNotPass()
    {
        // Arrange
        var questions = new[]
        {
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A"),
            new QuizQuestion("q3", new[] { "A", "B" }, correctOptionId: "B")
        };
        var answers = new[]
        {
            new SubmittedAnswer("q1", "B"),
            new SubmittedAnswer("q2", "A"),
            new SubmittedAnswer("q3", "A")
        };
        var grader = new QuizGrader();

        // Act
        var result = grader.Grade(questions, answers, 67m);

        // Assert
        Assert.That(result.Score, Is.EqualTo(2));
        Assert.That(result.Passed, Is.False);
    }
}
