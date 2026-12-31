<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-read-a-file-without-a-heading

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: a line with too many fields was not mentioned. It stops the output too, and with `--allow-ragged-csv-input` it gives a row longer than the heading, exit code 0. Two cases are added.
