<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-read-many-files-named-in-a-list

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 15 of 15 cases pass.

## Findings

1. Truth, fixed: a last name in the list with no newline after it is silently left out, and a list of one such name reads standard input. Neither was said; both said, with cases. Snip's own unit tests expect this, so it is not filed as a fault.
2. Truth, fixed: a later file with an extra column at the end does not stop the CSV output, and its records outrun the heading. Said, with a case.
