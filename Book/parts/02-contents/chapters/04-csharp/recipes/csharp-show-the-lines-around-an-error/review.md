# Review: csharp-show-the-lines-around-an-error

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A pattern beginning with a hyphen was read as an option. Added `--`. It is stated and cited, with no case of its own.
2. "A range past the end stops there" had no case, and `-m 1` was untested with one match. Added both (item 4).
3. Added the case of a pattern that cannot be read.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
