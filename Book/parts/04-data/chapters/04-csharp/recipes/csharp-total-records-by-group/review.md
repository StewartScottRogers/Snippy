# Review: csharp-total-records-by-group

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A file with no `qty` column threw `KeyNotFoundException`; a file with no rows or no `name` column printed nothing and reported success. Both now give a message and exit 1, with cases.
2. "A name of digits arrives as a JSON number" and the order of groups had no case that could fail. Added (item 4).
3. A value that is not a number is counted and adds 0, silently. Stated, with a case.
4. "1 rows" reworded.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- A value that is not a number being left out of the sum is Miller's own behaviour (checked against Miller 6.25.0), not a Snip fault; item 3 above is withdrawn. The text says "as in Miller".
- "No warning" now has a case.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
