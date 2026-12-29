# Review: csharp-test-a-filter-your-program-uses

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. "A broken filter explains itself" had no case: `wrong.cs` gives a wrong answer, not an error. Added `broken.cs` (item 4).
2. The reason for the empty case was not supported by the citation. Now names `add`, which gives `null` for `[]` (probed).
3. Said that the test holds its own copy of the filter.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- The language dependence is closed: the cases use `--minimum-expected-tests`, exit codes and the test's name. Verified with the .NET command line set to German, Japanese and French.
- `add` giving `null` for an empty list has a case.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
