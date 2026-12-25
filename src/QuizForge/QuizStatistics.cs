using System;
using System.Linq;

namespace QuizForge;

public static class QuizStatistics
{
    public static decimal CalcOverallScorePercentage(QuizResult[] results)
    {
        ArgumentNullException.ThrowIfNull(results);

        if (results.Length == 0)
            return 0m;

        return results.Average(
            result => result.Score * 100m / result.TotalQuestions);
    }
}
