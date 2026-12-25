# Quiz grading rules

These are the course example's rules, not rules of a particular learning platform.

## Business rules

- R1: Grade receives the quiz questions and submitted answers. It computes the score; the learner does not supply a trusted score, question count, or pass flag.
- R2: A correct answer earns one point. An incorrect or omitted answer earns zero. All quiz questions count when determining the percentage.
- R3: Match each submitted answer to a question by QuestionId, not by list position. Reject an unknown question, an option not offered for that question, or more than one answer to the same question.
- R4: Reaching the required percentage is enough to pass; equality is included. The pass decision uses the exact calculated percentage, without rounding before the comparison. QuestionResults associates each result with a QuestionId; no collection order is guaranteed.

### R5: Selected answers in grading and feedback

For a newly graded submission, every QuestionResult retains SelectedOptionId:
the submitted option for an answered question, or null for an omitted question.
The grading rules and calculated score are unchanged.

StudyFeedbackService forwards the selected option in each FeedbackReviewItem,
alongside the existing question ID, correct option and author explanation.
Correctly answered questions are excluded from ReviewItems. The association with
each question is required; the order of ReviewItems in FeedbackRequest is unspecified.

### R6: Feedback counts and successful attempts

FeedbackRequest.IncorrectCount counts submitted incorrect answers.
FeedbackRequest.UnansweredCount counts questions with no submitted answer.
These counts are calculated from the graded attempt's question results.

Passing the quiz does not remove remaining incorrect or unanswered questions
from the feedback context. An all-correct attempt has no review items and both
counts are zero. The provider's response and existing fallback/cancellation
behavior are preserved.

### R7: Provider resilience and caller cancellation

Retry FeedbackUnavailableException once, for at most two provider calls.
Retry the same feedback request; a successful retry supplies the returned text.
After two unavailable responses, return the existing author fallback.
Empty responses use the fallback without another attempt. Unexpected failures propagate.

Each provider attempt receives a token linked to the caller and a ten-second
cooperative deadline, published as StudyFeedbackService.DefaultTimeout.
If that deadline expires without caller cancellation, return the fallback.
Caller cancellation must reach the in-flight provider operation and propagate
as OperationCanceledException; it must not start a retry or return fallback.

## Existing API and scope for these demonstrations

Definitions come from a valid, trusted catalog: at least one question, unique question IDs, valid option IDs, one correct option per question. Validating catalog construction is outside this module.

Grade(QuizQuestion[] questions, SubmittedAnswer[] answers, decimal passingPercentage) returns QuizResult with Score, TotalQuestions, Passed, and QuestionResults. It has no Percentage property. One question result is returned for each quiz question; omitted answers have IsCorrect=false.

The supplied implementation rejects a passingPercentage below 0 or above 100 with ArgumentOutOfRangeException. It rejects the three invalid submissions in R3 with ArgumentException. These exception types are the concrete API choices inherited from the Module 1 code, not extra business rules invented by the assistant.

A listed but wrong answer is valid input and earns zero; an option not listed for the identified question is invalid input and is rejected. The grader does not save attempts. No storage guarantee is tested here.

The new feedback detail applies to attempts produced by the enriched grader.
A legacy serialized attempt without selected-option information cannot reliably
distinguish a wrong answer from an omission. Import or migration of such records
is outside this change. Optional constructor parameters preserve existing source
call sites; they do not recover missing historical data.
