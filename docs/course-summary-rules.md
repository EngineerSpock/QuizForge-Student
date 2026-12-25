# Course summary requirements

These rules assume that the published lessons and quiz stay the same between attempts.
Catalog validation, authentication and authorization fall outside this exercise.

| ID | Required behavior |
| --- | --- |
| C1 | A course is complete when all required lessons are complete AND at least one successful final-quiz attempt exists for this learner and course. Optional lessons are not required. |
| C2 | An unsuccessful attempt does not invalidate a previous success. Published content is unchanged. |
| C3 | Another learner's or another course's progress and attempts must not contribute to this summary. |

The summary reports learner/course identity, required completed/total counts,
whether a matching successful quiz attempt exists, and overall completion.
Stored quiz results are inputs to this service; grading is tested separately.
The attempt collection has no chronological-order guarantee. QuizAttempt has no
timestamp: do not interpret array position as the date of an attempt.

Reference data: learner-a, course-testing; lesson-1, lesson-2, lesson-3 are
required, and lesson-extra is optional. The final quiz has four questions and a
75% pass threshold: a saved 3/4 result is passed; a saved 2/4 result is not.

## API questions to resolve separately

C3 excludes progress that belongs to another learner or course. Should the service
throw `InvalidOperationException` when it receives such a record? If the store
returns no progress, should the summary report zero completed lessons?

Confirm both decisions before adding assertions for these cases. The eight cases
in [the test plan](../plan.md) use matching progress records. They can run while
the team decides how the service should handle missing progress, storage failures
and cancellation.
