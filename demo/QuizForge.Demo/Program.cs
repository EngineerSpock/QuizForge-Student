using QuizForge;

if (args.Contains("--workflow"))
{
    await WorkflowDemo.RunAsync();
    return;
}

var questions = new[]
{
    new QuizQuestion("q1", new[] { "A", "B" }, correctOptionId: "B"),
    new QuizQuestion("q2", new[] { "A", "B" }, correctOptionId: "A"),
    new QuizQuestion("q3", new[] { "A", "B" }, correctOptionId: "B"),
    new QuizQuestion("q4", new[] { "A", "B" }, correctOptionId: "A")
};

var answers = new[]
{
    new SubmittedAnswer("q1", "B"),
    new SubmittedAnswer("q2", "A"),
    new SubmittedAnswer("q3", "B"),
    new SubmittedAnswer("q4", "B")
};

var grader = new QuizGrader();
var result = grader.Grade(questions, answers, passingPercentage: 75m);

Console.WriteLine($"Score: {result.Score}/{result.TotalQuestions}");
Console.WriteLine($"Passed: {result.Passed}");
