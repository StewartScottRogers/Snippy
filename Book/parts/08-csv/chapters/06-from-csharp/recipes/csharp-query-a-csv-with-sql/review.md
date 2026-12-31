# Review: csharp-query-a-csv-with-sql

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `150.0` without `cast` had no case; added `plain.cs` (item 4).
2. `cast` to integer drops fractions, which the recipe did not say; said, with a case (item 5).
3. A file with a header and no rows fails with `no such table`; said, with a case (item 13).
4. `memory.cs` used one column, which made Snip warn that it could not find the delimiter. It now has two, and writes `StandardError`.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- "A temporary SQLite database": preview.6 runs the SQL with its own engine that follows SQLite, so the text now speaks of the dialect only.
- The header-only failure is csvkit's own behaviour (checked against csvkit 2.2.0), not a Snip fault. The text says so; the paragraph stays.
- Pasting a user's text into the query now has a case. The `--arg` remark is cut.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
