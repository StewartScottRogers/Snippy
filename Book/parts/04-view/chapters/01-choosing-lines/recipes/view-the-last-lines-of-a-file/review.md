<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-the-last-lines-of-a-file

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: the quotation marks were explained by PowerShell reading the colon as syntax. The bare form works in PowerShell 5.1, PowerShell 7, cmd.exe and bash, so the marks and the sentence are gone.

## Second review, 2027-01-01

Verdict: accept

The added case and paragraph (both ends of a file), by an AI that did not write them. Verified on Windows against snip 0.1.0-preview.6: 11 of 11 cases pass. Linux and macOS have not run the new cases.

1. Truth, fixed: "nothing marks the place where lines were left out" and, with several files, "nothing between them" hold only in a pipe or a file. With decorations on, as at a terminal, a line marked `8<` stands at the gap. The Discussion now says so.
2. Added a missing case, `left-out-lines-are-marked`, for that mark.

Snippy Lane Reviewer
