# Review: csharp-show-the-lines-around-an-error

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A pattern beginning with a hyphen was read as an option. Added `--`. It is stated and cited, with no case of its own.
2. "A range past the end stops there" had no case, and `-m 1` was untested with one match. Added both (item 4).
3. Added the case of a pattern that cannot be read.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- `--` before a hyphen pattern now has its own case (item 1 above, closed).
- That the pattern is a regular expression has a case.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
