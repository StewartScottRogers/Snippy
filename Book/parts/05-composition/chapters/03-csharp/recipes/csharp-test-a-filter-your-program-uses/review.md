# Review: csharp-test-a-filter-your-program-uses

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. "A broken filter explains itself" had no case: `wrong.cs` gives a wrong answer, not an error. Added `broken.cs` (item 4).
2. The reason for the empty case was not supported by the citation. Now names `add`, which gives `null` for `[]` (probed).
3. Said that the test holds its own copy of the filter.

The expected output (`total:`, `succeeded:`) is the test platform's English; a machine set to another language may fail the cases.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
