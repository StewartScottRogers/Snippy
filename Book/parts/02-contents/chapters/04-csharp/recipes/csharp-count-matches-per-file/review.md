# Review: csharp-count-matches-per-file

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. On Linux and macOS, replacing `\` with `/` damaged a name holding a backslash. Now `--path-separator /` (item 5).
2. A name holding a line break threw. Records are now read as name, NUL, count. No case: Windows cannot hold such a name.
3. A pattern beginning with a hyphen was read as an option. Added `--`, with a case.
4. "A line with the word twice counts once", the sort by name and the failure had no case that could fail. Added (item 4).

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
