# Review: csharp-query-json-with-a-filter

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `-r` did nothing for numbers; removed (item 3).
2. A missing file or a failed run printed nothing; the program now writes `StandardError`.
3. Added that `--arg` always makes a string, citing jq (item 13).

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Cases added for a value pasted into the filter, and for `--arg` against `--argjson`.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
