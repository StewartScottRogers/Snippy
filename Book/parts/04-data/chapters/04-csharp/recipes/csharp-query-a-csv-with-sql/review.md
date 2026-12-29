# Review: csharp-query-a-csv-with-sql

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `150.0` without `cast` had no case; added `plain.cs` (item 4).
2. `cast` to integer drops fractions, which the recipe did not say; said, with a case (item 5).
3. A file with a header and no rows fails with `no such table`; said, with a case (item 13).
4. `memory.cs` used one column, which made Snip warn that it could not find the delimiter. It now has two, and writes `StandardError`.

For the author: the header-only failure may be a fault in Snip. If so, that case will break when it is fixed, and the paragraph goes.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
