<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-only-the-lines-you-changed

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Reader, fixed: pasted into Windows PowerShell 5.1, the setup line with `>` writes UTF-16, Git takes the file for binary, and the Solution prints nothing with exit code 0. The Discussion says so. Seen in 5.1; no case, since cases do not run there.
2. Truth, fixed: the text said that the line before a removed one is always printed. When the first line of a file is removed, it is the line after. The sentence now speaks of this example only.
