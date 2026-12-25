# Agent testing instructions

Run these commands from the repository root. global.json pins SDK 10.0.114 with roll-forward disabled. The test project targets net10.0 and uses NUnit 4, the NUnit 3 adapter and NSubstitute.

## Build and run

1. Build the solution, including the tests.

```powershell
dotnet build QuizForge.slnx
```

2. List the tests in the built assembly.

```powershell
dotnet test tests/QuizForge.Tests/QuizForge.Tests.csproj --no-build --list-tests
```

3. Run the fixture that implements the current plan. Set the filter to its namespace and class name, as in this course-summary example.

```powershell
dotnet test tests/QuizForge.Tests/QuizForge.Tests.csproj --no-build --filter 'FullyQualifiedName~QuizForge.Tests.CourseSummaryServiceTests' --results-directory "$PWD/artifacts/m6" --logger 'trx;LogFileName=summary.trx' -- RunConfiguration.TreatNoTestsAsError=true
```

4. Run the full suite and save its report separately from the focused run. The course-summary plan uses artifacts/m6/summary.trx and artifacts/m6/full.trx. For another feature, use the report paths in its own test plan for both commands.

```powershell
dotnet test QuizForge.slnx --no-build --results-directory "$PWD/artifacts/m6" --logger 'trx;LogFileName=full.trx' -- RunConfiguration.TreatNoTestsAsError=true
```

Rebuild after editing tests or production code. Match the discovered names to the IDs in the current test plan and verify the focused run actually executed the intended rows. If the filter selects zero cases, inspect discovery and the fixture name before reporting a result.

## Fixture conventions

- Place fixtures in tests/QuizForge.Tests under the QuizForge.Tests namespace. Name tests for the method, scenario and observable outcome. See QuizServiceTests.cs for Arrange, Act and Assert in an asynchronous service test.
- Use `[Test]` for a single scenario. For related rows, give each inline `[TestCase]` a `TestName`, or name each `[TestCaseSource]` row with `TestCaseData.SetName(...)`. Include each plan ID in its discovered case name. See QuizGraderBoundaryTests.cs for a named case source.
- Arrange fresh substitutes and service state per test. Choose test data that matches the plan. For the course-summary cases, CourseExamples.cs supplies the course definition. Set substitute return values explicitly. Await the public service operation in an async Task test, then use Assert.That with literal expected values. Group related field assertions if that improves failure reporting.

## Review the diff

Check changed and newly added files. Match each new case’s setup, call and assertions to its plan row. Inspect helper defaults and substitutes for hidden filtering, sorting or shared mutable data. Verify that assertions check the observable result and that expected values are independent of production calculations. Check for weakened assertions, skipped or duplicated cases, and unrelated changes to application code, fixtures or package versions. Record which cases discovery listed, which the filter executed, and the full-suite result or the specific command that failed.

## When to ask for a decision

Use the approved requirements and test plan for the feature under review. For the course summary, these are the [course summary rules](course-summary-rules.md) and [plan.md](../plan.md). If a run disagrees, first check the setup, selected case and assertion. For a correctly arranged case with an approved expectation, report the expected and actual values and the failing case ID. Ask the owner before changing that expectation, choosing between conflicting requirements or adding a test for a policy the requirements leave open. Keep the concrete examples and outstanding policy questions in the plan.
