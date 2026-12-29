# Review: csharp-total-records-by-group

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A file with no `qty` column threw `KeyNotFoundException`; a file with no rows or no `name` column printed nothing and reported success. Both now give a message and exit 1, with cases.
2. "A name of digits arrives as a JSON number" and the order of groups had no case that could fail. Added (item 4).
3. A value that is not a number is counted and adds 0, silently. Stated, with a case. Suspected fault in Snip: Miller reports such a value instead. Not compared with `mlr` here.
4. "1 rows" reworded.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
