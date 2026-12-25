# Candidate cases for answer validation

Use q1: options A/B, correct B; q2: options A/C, correct C.

| ID | Candidate | Proposed outcome | Review decision |
|---|---|---|---|
| C1 | q99=B | Reject unknown question | Keep |
| C2 | absent=B | Reject unknown question | Remove: only spelling differs from C1 |
| C3 | q2=B | Reject option belonging only to q1 | Keep; distinct from a listed but incorrect option |
| C4 | q1=B, then q1=A | Reject duplicate answer to one question | Keep |
| C5 | Answer q1 correctly and omit q2 | Omitted question reported incorrect | Already checked by QuizGraderScoringTests; do not add a duplicate |
| GAP | Submit valid mixed answers in a different order | Preserve ID-to-result mapping | Add q2=A, q1=B; expect q1=true, q2=false, Score=1, Passed=false |

Only C1/C3/C4 are exception cases. The added permutation is valid and needs result assertions, not the exception test body. Existing tests are retained.
