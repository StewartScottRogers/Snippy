<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-quote-every-value-for-another-program

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: "The command shown" pointed at no command, and the paragraph was silent about PowerShell, where `"\\"` reaches the program as two characters and fails. Tried in Windows PowerShell 5.1 and the Command Prompt; the prose now says to write `'\'` in PowerShell.
2. Truth, fixed: the failing `-U 3` run prints whatever came before the first value needing an escape, not the heading as such. Said so.

2026-12-27, reviewed again for Snippy.Snip 0.1.0-preview.4, accept. `-U 2` now works and writes `007` as `7`; said, with the case. The end-of-line case used `~`, which `csvformat` on Windows turns into the home folder, as csvkit 2.2.0 does: not a fault of `snip`. It now uses `;`, and the Windows behavior has its own cases. 11 of 11 cases for Windows pass; the Linux and macOS case has not run there yet.
