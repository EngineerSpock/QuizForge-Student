# Testing CourseSummaryService

Read [the test plan](summary-test-plan.md) and compare each assigned case with
`CourseSummaryService`, `CourseProgress`, `CourseExamples` and the existing test methods.
Identify the inputs and expected result for each case before editing the suite.

The default allowed edit is `tests/QuizForge.Tests/CourseSummaryServiceTests.cs`,
with small local helper methods in that file. Product code, package versions,
other suites and existing expectations are read-only unless the task author
explicitly authorizes a change. Preserve unrelated working-tree changes.

Use NUnit Assert.That and NSubstitute for the catalog/store boundaries. Keep the
real progress calculation. Construct independent data and use literal expected
values justified by the stated requirements. Keep learner and course variations
separate. Do not configure every ID to return the same record, assert incidental
exception wording, or calculate expected results by calling the SUT.

Run the focused suite and check which cases NUnit discovered and executed.
Compare each result with the plan, then run the full suite. Report the commands,
results and changed files. If the service disagrees with a requirement, include
the failing input and the expected and actual values.

No live model, network service or database belongs in these unit tests. Use explicit
completed, failed, canceled or pending tasks to arrange asynchronous behavior.
Keep cancellation observable at entry and when a dependency returns after canceling.
