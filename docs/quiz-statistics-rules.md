# Quiz statistics requirements

These rules describe a summary across completed quizzes, not the grading of an individual quiz.

- Each quiz contributes equally, regardless of its number of questions. Calculate each quiz's percentage and return their arithmetic mean, without rounding first.
- For results of 1/2 and 8/8, the overall percentage is (50 + 100) / 2 = 75.
- Preserve the existing input policy: an empty collection returns zero; a null collection throws ArgumentNullException. The exact exception message is not a contract.

Inputs are valid QuizResult values: each quiz has at least one question, and Score is between zero and TotalQuestions. Validating result construction is outside this demonstration.
