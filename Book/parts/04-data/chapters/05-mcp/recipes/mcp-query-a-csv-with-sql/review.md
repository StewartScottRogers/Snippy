# Review: mcp-query-a-csv-with-sql

Verdict: accept with findings, fixed by the reviewer (2026-12-29).

1. A word in a column of numbers silently turns the column to text, and `SUM` counts it as nothing. Said and cased.
2. A file with a heading and no rows fails with `no such table`. Said and cased. csvkit 2.2.0 does the same, so it is no Snip fault.

- `ATTACH`, `VACUUM INTO` and `PRAGMA` were tried through `--query`: each is refused and no file is made.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container, not as root). macOS not run.

Accepted by the author on 2026-12-29.
