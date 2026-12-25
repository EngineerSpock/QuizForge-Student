using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizForge;

public sealed class QuizGrader
{
    public QuizResult Grade(
        QuizQuestion[] questions,
        SubmittedAnswer[] answers,
        decimal passingPercentage)
    {
        ArgumentNullException.ThrowIfNull(questions);
        ArgumentNullException.ThrowIfNull(answers);

        if (questions.Length == 0)
        {
            throw new ArgumentException(
                "A quiz must contain at least one question.", nameof(questions));
        }

        if (passingPercentage < 0m || passingPercentage > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(passingPercentage));
        }

        // Question definitions come from a valid, trusted course catalog.
        var questionsById = questions.ToDictionary(q => q.Id);
        var answeredQuestionIds = new HashSet<string>();
        var correctQuestionIds = new HashSet<string>();
        int score = 0;

        foreach (var answer in answers)
        {
            ArgumentNullException.ThrowIfNull(answer);

            if (!questionsById.TryGetValue(answer.QuestionId, out var question))
            {
                throw new ArgumentException(
                    $"Unknown question: {answer.QuestionId}.", nameof(answers));
            }

            if (!question.OptionIds.Contains(answer.OptionId))
            {
                throw new ArgumentException(
                    $"Invalid option for question: {answer.QuestionId}.",
                    nameof(answers));
            }

            if (!answeredQuestionIds.Add(answer.QuestionId))
            {
                throw new ArgumentException(
                    $"Duplicate answer for question: {answer.QuestionId}.",
                    nameof(answers));
            }

            if (answer.OptionId == question.CorrectOptionId)
            {
                score++;
                correctQuestionIds.Add(question.Id);
            }
        }

        decimal percentage = score * 100m / questions.Length;
        bool passed = percentage >= passingPercentage;

        var questionResults = questions.Select(question => new QuestionResult(
            question.Id,
            correctQuestionIds.Contains(question.Id)));

        return new QuizResult(
            score, questions.Length, passed,
            questionResults.ToArray());
    }
}
