<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-check-files-from-a-list

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Reader, fixed: the Solution finds nothing in Windows PowerShell 5.1, which ends each line in a pipe with CR LF. The Discussion says so and gives the way round, `snip find ... -X snip duplicates`, tried there and backed by a case.
2. Truth, fixed: a list saved with Windows line endings finds nothing in any shell. A warning and a case are added.
3. Truth, fixed: the pattern for `-0` accepted any two photos. It now names the two copies. The case for a list that is ignored now requires an empty standard error.
4. Program: `snip duplicates` keeps the carriage return as part of the name, so its message shows a name that looks right.

2026-12-27, Snip 0.1.0-preview.4: on Windows a name from standard input now loses the carriage return before its line feed (Snip ADR-0382), so the warning about Windows PowerShell 5.1 finding nothing is gone. Linux and macOS are unchanged. Cases are split by platform. The sentences on accents and `-0` in 5.1 have no case; `-0` was tried by hand in 5.1.
