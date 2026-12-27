<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-quote-every-value-for-another-program

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: "The command shown" pointed at no command, and the paragraph was silent about PowerShell, where `"\\"` reaches the program as two characters and fails. Tried in Windows PowerShell 5.1 and the Command Prompt; the prose now says to write `'\'` in PowerShell.
2. Truth, fixed: the failing `-U 3` run prints whatever came before the first value needing an escape, not the heading as such. Said so.
