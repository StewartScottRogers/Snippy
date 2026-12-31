<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-handle-names-with-spaces

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 7 of 7 cases pass.

## Findings

1. Fitness, fixed: the headings travel to the next program as if they were names, and the only remedy given, `-e`, drops a file of each group. `-f ""` keeps every name, and has a case.
2. Reader, fixed: Windows PowerShell 5.1 drops the empty text after `-f`, and the command then finds nothing. The Discussion says so. The Solution itself works there.
3. Truth, fixed: two patterns were too loose. The one for `-0` in both directions accepted any two photos, and the one for an unquoted name checked only the first half.
4. Truth: no case has a new line in a name, since Windows does not allow one.
