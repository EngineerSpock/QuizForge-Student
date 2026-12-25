# Course summary test plan

The 22 cases below exercise `CourseSummaryService` with real progress calculations
and controlled responses from the catalog and stores.

| Item | Requirement and implemented test method | Cases |
| --- | --- | --- |
| S1 / C1 | `GetAsync_CompletionConditions_RequiresBoth`: all four required-progress/pass combinations; optional completion cannot replace a required lesson. | 4 |
| S2 / C2 | `GetAsync_PassedAndFailedAttempts_PreservesSuccessRegardlessOfOrder`: any prior success counts, in either returned order. | 2 |
| S3–S4 / C3 | `GetAsync_ForeignSuccessfulAttempt_DoesNotCount`: another learner and another course tested separately. | 2 |
| Empty history | `GetAsync_NoAttempts_QuizConditionIsFalse`. | 1 |
| S5 / D2 | `GetAsync_MissingProgress_ReportsZeroRequiredCompleted`: absent progress means zero completed required lessons. | 1 |
| S6 / D3 | `GetAsync_ForeignProgress_RejectsRecord`: mismatched learner/course progress throws InvalidOperationException. | 2 |
| Summary identity | `GetAsync_RequestedIdentity_IncludesItInSummary`: preserve the requested learner/course IDs, with and without stored progress. | 2 |
| Store boundary | `GetAsync_RequestedIdentitiesAndToken_UsesThemAtBothStores`: exact learner, course and token. | 1 |
| S7 / L3, C1 | `GetAsync_OptionalCompletion_PreservesRequiredProgressAndCompletion`: exercise solution. | 1 |
| S8 / read errors | `GetAsync_StoreFailure_PropagatesError`: either store can fail; no invented completed result. | 2 |
| S8 / cancellation | `GetAsync_StoreCancels_PropagatesCancellation`: cancellation during either read propagates. | 2 |
| Cancellation review | `GetAsync_AlreadyCanceled_DoesNotReadDependencies` and `GetAsync_StoreReturnsAfterCancellation_DoesNotReportCompletion`. | 2 |

## Run the summary tests and the full suite

```powershell
dotnet test tests/QuizForge.Tests/QuizForge.Tests.csproj --filter FullyQualifiedName~CourseSummaryServiceTests
dotnet test QuizForge.slnx
```

When reviewing the Stryker report, check whether the tests catch a change from
`&&` to `||` in the completion rule. The exception message can vary because the
contract specifies the exception type only.

## Persistence checks

The persisted completion path is covered separately by CourseProgressServiceTests
and the Integration-category StorageAdapterTests. The workflow test method completes
lessons through new service/store instances, reloads the summary, and verifies the
transition from incomplete to complete. It also checks duplicate completion,
optional completion and unknown-lesson rejection without replacing input files.
