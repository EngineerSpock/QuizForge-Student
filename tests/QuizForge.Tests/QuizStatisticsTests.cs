using System;
using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class QuizStatisticsTests
{
    [Test]
    public void CalcOverallScorePercentage_NullResults_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => QuizStatistics.CalcOverallScorePercentage(null!));
    }

    [Test]
    public void CalcOverallScorePercentage_NoResults_ReturnsZero()
    {
        // Arrange
        var results = Array.Empty<QuizResult>();

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(0m));
    }

    [Test]
    public void CalcOverallScorePercentage_OneQuiz_ReturnsItsPercentage()
    {
        // Arrange
        var results = new[] { CreateResult(3, 4, passed: true) };

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(75m));
    }

    [Test]
    public void CalcOverallScorePercentage_NoCorrectAnswers_ReturnsZero()
    {
        // Arrange
        var results = new[]
        {
            CreateResult(0, 2, passed: false),
            CreateResult(0, 8, passed: false)
        };

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(0m));
    }

    [Test]
    public void CalcOverallScorePercentage_AllAnswersCorrect_ReturnsOneHundred()
    {
        // Arrange
        var results = new[]
        {
            CreateResult(2, 2, passed: true),
            CreateResult(8, 8, passed: true)
        };

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(100m));
    }

    [Test]
    public void CalcOverallScorePercentage_DifferentQuizSizes_WeightsQuizzesEqually()
    {
        // Arrange
        var results = new[]
        {
            CreateResult(1, 2, passed: false),
            CreateResult(8, 8, passed: true)
        };

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(75m));
    }

    [Test]
    public void CalcOverallScorePercentage_EqualQuizSizes_ReturnsCombinedPercentage()
    {
        // Arrange
        var results = new[]
        {
            CreateResult(1, 4, passed: false),
            CreateResult(4, 4, passed: true)
        };

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(62.5m));
    }

    [Test]
    public void CalcOverallScorePercentage_FractionalResult_PreservesFraction()
    {
        // Arrange
        var results = new[] { CreateResult(1, 8, passed: false) };

        // Act
        var percentage = QuizStatistics.CalcOverallScorePercentage(results);

        // Assert
        Assert.That(percentage, Is.EqualTo(12.5m));
    }

    [Test]
    public void CalcOverallScorePercentage_ReorderedQuizzes_ReturnsSamePercentage()
    {
        // Arrange
        var first = CreateResult(1, 2, passed: false);
        var second = CreateResult(8, 8, passed: true);
        var originalOrder = new[] { first, second };
        var reversedOrder = new[] { second, first };

        // Act
        var originalPercentage =
            QuizStatistics.CalcOverallScorePercentage(originalOrder);
        var reversedPercentage =
            QuizStatistics.CalcOverallScorePercentage(reversedOrder);

        // Assert
        Assert.That(reversedPercentage, Is.EqualTo(originalPercentage));
    }

    private static QuizResult CreateResult(int score, int totalQuestions, bool passed)
    {
        var questionResults = new QuestionResult[totalQuestions];
        for (int index = 0; index < totalQuestions; index++)
        {
            questionResults[index] = new QuestionResult(
                $"q{index + 1}", isCorrect: index < score);
        }

        return new QuizResult(score, totalQuestions, passed, questionResults);
    }
}
