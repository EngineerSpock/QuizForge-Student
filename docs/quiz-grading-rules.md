# Quiz grading rules

These are the course example's rules, not rules of a particular learning platform.

## Business rules

- R1: Grade receives the quiz questions and submitted answers. It computes the score; the learner does not supply a trusted score, question count, or pass flag.
- R2: A correct answer earns one point. An incorrect or omitted answer earns zero. All quiz questions count when determining the percentage.
- R3: Match each submitted answer to a question by QuestionId, not by list position. Reject an unknown question, an option not offered for that question, or more than one answer to the same question.
- R4: Reaching the required percentage is enough to pass; equality is included. The pass decision uses the exact calculated percentage, without rounding before the comparison. QuestionResults associates each result with a QuestionId; no collection order is guaranteed.

## Existing API and scope for these demonstrations

Definitions come from a valid, trusted catalog: at least one question, unique question IDs, valid option IDs, one correct option per question. Validating catalog construction is outside this module.

Grade(QuizQuestion[] questions, SubmittedAnswer[] answers, decimal passingPercentage) returns QuizResult with Score, TotalQuestions, Passed, and QuestionResults. It has no Percentage property. One question result is returned for each quiz question; omitted answers have IsCorrect=false.

The supplied implementation rejects a passingPercentage below 0 or above 100 with ArgumentOutOfRangeException. It rejects the three invalid submissions in R3 with ArgumentException. These exception types are the concrete API choices inherited from the Module 1 code, not extra business rules invented by the assistant.

A listed but wrong answer is valid input and earns zero; an option not listed for the identified question is invalid input and is rejected. The grader does not save attempts. No storage guarantee is tested here.
