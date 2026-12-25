using System;
using System.Linq;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizGraderSubmissionTests
{
    private static QuizQuestion[] CreateQuestions()
    {
        return new[]
        {
            new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
            new QuizQuestion("q2", new[] { "A", "C" }, correctOptionId: "C")
        };
    }

    public static TestCaseData[] InvalidSubmissions()
    {
        return new[]
        {
            new TestCaseData((object)new[]
            {
                new SubmittedAnswer("q99", "B")
            }).SetName("Grade_UnknownQuestionRejected"),

            new TestCaseData((object)new[]
            {
                new SubmittedAnswer("q2", "B")
            }).SetName("Grade_OptionFromAnotherQuestionRejected"),

            new TestCaseData((object)new[]
            {
                new SubmittedAnswer("q1", "B"),
                new SubmittedAnswer("q1", "A")
            }).SetName("Grade_DuplicateQuestionAnswerRejected")
        };
    }

    [TestCaseSource(nameof(InvalidSubmissions))]
    public void Grade_InvalidSubmission_ThrowsArgumentException(
        SubmittedAnswer[] answers)
    {
        // Arrange
        var questions = CreateQuestions();
        var grader = new QuizGrader();

        // Act / Assert
        Assert.Throws<ArgumentException>(
            () => grader.Grade(questions, answers, 75m));
    }

    [Test]
    public void Grade_ReorderedAnswers_KeepQuestionResults()
    {
        // Arrange
        var questions = CreateQuestions();
        var answers = new[]
        {
            new SubmittedAnswer("q2", "A"),
            new SubmittedAnswer("q1", "B")
        };
        var expected = new[] { ("q1", true), ("q2", false) };
        var grader = new QuizGrader();

        // Act
        var result = grader.Grade(questions, answers, 75m);

        // Assert
        Assert.That(result.Score, Is.EqualTo(1));
        Assert.That(result.Passed, Is.False);
        var actual = result.QuestionResults
            .Select(item => (item.QuestionId, item.IsCorrect))
            .ToArray();
        Assert.That(actual, Is.EquivalentTo(expected));
    }
}
