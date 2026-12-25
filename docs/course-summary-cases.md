# QuizForge course summary — reviewed cases

Here are our eight cases for the QuizForge course summary. The request and the
saved lesson progress belong to `learner-a` on `course-testing`.

## P1 — Completion

The four completion cases we reviewed:

| Required lessons finished | One saved final quiz attempt | Expected course status |
| --- | --- | --- |
| 3 of 3 | Pass | Complete |
| 3 of 3 | Fail | Incomplete |
| 1 of 3 | Pass | Incomplete |
| 1 of 3 | Fail | Incomplete |

The three required lessons are `lesson-1`, `lesson-2` and `lesson-3`. In the
3-of-3 rows, leave the optional `lesson-extra` unfinished. In the 1-of-3 rows,
the learner finished `lesson-1` and `lesson-extra`. Each P1 attempt belongs to
`learner-a` on `course-testing`.

Our first regression concern is the third row: the learner passed but still
has two required lessons to finish.

## P2 — Retakes

All three required lessons are finished. The learner passed, then failed a
retake. The course content stayed the same. Have the store return the same
two saved attempts in both orders. Both summaries should show a passed quiz
and a completed course.

## P3 — Matching learner and course IDs

All three required lessons are finished. Return exactly one pass in each case:

- `learner-b` on `course-testing` in one case.
- `learner-a` on `course-other` in the other.

For this exercise, ignore that attempt. Both summaries should show no matching
quiz pass and an incomplete course.

## Scope

Keep empty attempt lists, missing or foreign lesson progress, storage failures
and cancellation outside the eight. Track real-store and conditional client
checks separately.
