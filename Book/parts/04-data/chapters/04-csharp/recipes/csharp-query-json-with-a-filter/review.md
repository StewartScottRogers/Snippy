# Review: csharp-query-json-with-a-filter

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `-r` did nothing for numbers; removed (item 3).
2. A missing file or a failed run printed nothing; the program now writes `StandardError`.
3. Added that `--arg` always makes a string, citing jq (item 13).

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
