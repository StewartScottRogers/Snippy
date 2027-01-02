<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: agents-get-results-as-json

Verdict: accept, with minor findings the reviewer fixed

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 9 of 9 cases pass. Linux and macOS not run.

## Findings

1. Truth, fixed: added a case that each message of `search --json` is on its own line with a type; the help case now also proves that snip has no option of its own for the form of output.
2. Machine, fixed: the `csvstat` case passed without `-c`, and the `disk` case asked for one file of the three. Both are anchored now.
3. Simplest, fixed: dropped `-np` from `disk -o-`, which the Discussion did not explain and the result does not need.
4. Reader, fixed: split a long paragraph, and pointed See Also at `search-read-results-as-json`.

Accepted by the author on 2026-12-29.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

No findings.

`diff` writing text only agrees with case `the-list-of-formats`.

Snippy Lane Reviewer
