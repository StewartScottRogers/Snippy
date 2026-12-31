# Review: csharp-pass-output-to-another-command

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. The order of equally ranked names followed the order of the walk. The names are now sorted before `fuzzy` sees them, and the case expects exact output.
2. Nothing proved that `-e` mattered; a `.png` with a matching name now does (item 4).
3. Added cases for a first command that finds nothing and one that fails. The folder is now an argument.
4. `--no-extended` added, as in the ranking recipe. Said that names go one to a line.
5. `A shell pipe hides a failure` now says `by default`, since `pipefail` changes it (item 5).

Second pass (2026-12-29), every sentence checked against a case or a citation:

- A name with a line break was split. The program now uses `find -0` and `fuzzy --read0 --print0`, with a case on Linux and macOS.
- `--no-extended` now has a case.
- The claim about shell pipes could not be cased on every system; cut.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
