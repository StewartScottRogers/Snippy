<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-files-one-per-line

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: a list saved in its own folder "may appear in its own list", the recipe said. It does, and a case shows it.
2. Truth, fixed: that a script can tell an empty listing from a missing folder had only the missing folder as a case. One for exit 0 with nothing to list is added, and `-D` is named.
3. Reader, fixed: in Windows PowerShell 5.1 `>` writes UTF-16, which was seen there. The Discussion says so. No case can run it.
