<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-read-oddly-quoted-files

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 17 of 17 cases pass. Linux and macOS have not been run.

## Findings

1. Machine (12), fixed: the `-u 3` case passed without `-u 3`, and the `-b -p` case passed without `-b`. Each option now has a case that fails without it, and the prose says what `-b` does.
2. Truth (4), fixed: cases added for spaces kept in values, a quotation mark never closed, and the same options with `csvsql`; "the other `snip csv` commands" narrowed to `csvsql`.
3. CSV spelled out (9).

Accepted by the author on 2026-12-29.

## Review of 2027-01-01: the input options of `csvgrep` and `csvclean` added

Verdict: accept (no findings)

All cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Each new option has a case that fails without it. Linux and macOS have not been run.

Snippy Lane Reviewer

## Review of 2027-01-01: the input options for eight more tools

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md. 59 of 59 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Truth (4), fixed: that the guess can settle the quote character by itself had no case. Two added.

Snippy Lane Reviewer
