using System.Net.Http.Headers;
using QuizForge;

internal static class WorkflowDemo
{
    public static async Task RunAsync()
    {
        var directory = Directory.CreateTempSubdirectory("quizforge-demo-").FullName;
        try
        {
            var questions = new[]
            {
                new QuizQuestion("q1", new[] { "A", "B" }, "B"),
                new QuizQuestion("q2", new[] { "A", "B" }, "A"),
                new QuizQuestion("q3", new[] { "A", "B" }, "B"),
                new QuizQuestion("q4", new[] { "A", "B" }, "A")
            };
            var quiz = new QuizDefinition("quiz-testing-final", questions, 75m,
                questions.ToDictionary(q => q.Id, q =>
                    $"The correct option for {q.Id} is {q.CorrectOptionId}."));
            var course = new CourseDefinition("course-testing", quiz);
            var catalog = new CourseCatalog(new[] { course });
            var attempts = new QuizAttemptStore(Path.Combine(directory, "attempts.jsonl"));
            var submissions = new QuizService(catalog, attempts, new QuizGrader());
            var attempt = await submissions.SubmitAsync("learner-a", course.Id, new[]
            {
                new SubmittedAnswer("q1", "B"), new SubmittedAnswer("q2", "A"),
                new SubmittedAnswer("q3", "B"), new SubmittedAnswer("q4", "B")
            }, CancellationToken.None);
            Console.WriteLine(
                $"Saved attempt: {attempt.Result.Score}/{attempt.Result.TotalQuestions}; " +
                $"passed: {attempt.Result.Passed}");

            var endpoint = Environment.GetEnvironmentVariable("QUIZFORGE_FEEDBACK_ENDPOINT");
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                Console.WriteLine("Feedback gateway is not configured. " +
                                  "Feedback behavior is covered by controlled tests.");
                return;
            }
            using var http = new HttpClient { BaseAddress = new Uri(endpoint) };
            var bearer = Environment.GetEnvironmentVariable("QUIZFORGE_FEEDBACK_TOKEN");
            if (!string.IsNullOrWhiteSpace(bearer))
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    "Bearer", bearer);
            var feedback = new StudyFeedbackService(catalog, new CloudFeedbackClient(http));
            Console.WriteLine(await feedback.GetAsync(attempt, CancellationToken.None));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
