# Course summary test plan

Exercise CourseSummaryService.GetAsync("learner-a", "course-testing", CancellationToken.None) in all eight cases. The catalog returns CourseExamples.WithOptionalLesson(). The required lessons are lesson-1, lesson-2 and lesson-3. The only optional lesson is lesson-extra. The progress store always returns a record owned by learner-a on course-testing with exactly the completed IDs shown below.

## P1 — Completion with one matching attempt (C1)

Each row has exactly one saved attempt owned by learner-a on course-testing. Pass means a stored score of 3/4 with Passed = true. Fail means a stored score of 2/4 with Passed = false.

| Case | Completed lesson IDs | Saved result | LearnerId | CourseId | RequiredCompletedCount | RequiredTotalCount | HasPassedQuiz | IsCompleted |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| P1a | lesson-1, lesson-2, lesson-3 | Pass | learner-a | course-testing | 3 | 3 | true | true |
| P1b | lesson-1, lesson-2, lesson-3 | Fail | learner-a | course-testing | 3 | 3 | false | false |
| P1c | lesson-1, lesson-extra | Pass | learner-a | course-testing | 1 | 3 | true | false |
| P1d | lesson-1, lesson-extra | Fail | learner-a | course-testing | 1 | 3 | false | false |

P1c is the priority regression. The learner has passed the quiz, but lesson-2 and lesson-3 remain unfinished.

## P2 — Pass followed by a failed retake (C2)

For both rows the completed IDs are exactly lesson-1, lesson-2 and lesson-3. Course content is unchanged. Both attempts belong to learner-a on course-testing. The learner passed and later failed. Vary only the order in which the store returns those two records. The list has no chronological guarantee.

| Case | Attempts in returned order | HasPassedQuiz | IsCompleted |
| --- | --- | --- | --- |
| P2a | Pass (3/4), Fail (2/4) | true | true |
| P2b | Fail (2/4), Pass (3/4) | true | true |

## P3 — A pass belonging to another learner or course (C3)

For both rows the completed IDs are exactly lesson-1, lesson-2 and lesson-3. The attempt store returns exactly the one passing record shown for that row.

| Case | Attempt learner | Attempt course | Saved result | HasPassedQuiz | IsCompleted |
| --- | --- | --- | --- | --- | --- |
| P3a | learner-b | course-testing | Pass (3/4) | false | false |
| P3b | learner-a | course-other | Pass (3/4) | false | false |

For this exercise, ignore an attempt when its learner ID or course ID differs from the request. Each row therefore has zero matching passes. That makes HasPassedQuiz false, and C1 makes IsCompleted false even though all three required lessons are complete.

## Test data and coverage review

Create fresh catalog, progress-store and attempt-store substitutes and a fresh service for each row. Build progress and attempt records directly from the row inputs. Supply stored quiz results directly without invoking the grader. Configure the attempt-store return to include exactly the listed records in the listed order, including the foreign record in each P3 case. Hard-code expected summary values from the tables so errors in the service cannot also generate the expected values.

Give each NUnit case its row ID. Review the suite against the tables in [the course summary rules](docs/course-summary-rules.md) and this plan. Account for four P1 cases, two P2 cases and two P3 cases. For each ID, verify the actual arranged inputs and each requested assertion, then confirm all eight IDs are discovered and pass. Counts or a green run alone cannot show that P1c checked both flags or that P3 varied each identity independently.

## Execution record

After implementation, copy the exact discovered test name for each row and its actual outcome from the focused TRX file. Acceptance requires all eight distinct rows to run and pass, with zero skipped. Confirm the full suite also passes.

| Case | Discovered test name | Actual result |
| --- | --- | --- |
| P1a | Pending | Pending |
| P1b | Pending | Pending |
| P1c | Pending | Pending |
| P1d | Pending | Pending |
| P2a | Pending | Pending |
| P2b | Pending | Pending |
| P3a | Pending | Pending |
| P3b | Pending | Pending |

| Run | Result | Evidence after execution |
| --- | --- | --- |
| Focused | Pending | artifacts/m6/summary.trx |
| Full suite | Pending | artifacts/m6/full.trx |

## Separate follow-up work

- Foreign progress. C3 excludes another learner’s or course’s progress. Confirm how the API signals a foreign record and whether the proposed InvalidOperationException is part of the contract.
- Missing progress. Confirm whether absent progress should report zero completed lessons before specifying that check.
- Other inputs and failures. Empty attempt lists, storage failures and cancellation are outside these eight cases. Establish service-level expectations for failures and cancellation before adding tests.
- Real-store checks. Track persistence and retrieval against real stores as integration work.
- Conditional client checks. If a client consumes this summary, track its presentation of the returned flags separately from the service suite.
