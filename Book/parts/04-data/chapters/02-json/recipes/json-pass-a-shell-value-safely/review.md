<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-pass-a-shell-value-safely

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: a value after `--args` that begins with a hyphen is read as an option, which matters in a recipe about safety. `--args --` prevents it, and `--arg` is not affected. Said, with three cases.
2. Truth, fixed: Windows PowerShell 5.1 drops the double quotes inside a value. Seen here, and said; it is about the shell and has no case.
