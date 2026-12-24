<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-total-a-filtered-csv

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: `stats1` counts `1,200.50` and `010` but leaves them out of the sum, with no message and exit code 0, so the total is wrong and nothing shows it. A warning, two cases and a second command that adds them, `csvstat --sum`, are added. It looks like a fault in `snip data`: its arithmetic gives `(error)` for such a value.
2. Truth, fixed: the count was said to be the number of rows matched. A row with an empty amount is not counted.
3. Truth, fixed: Windows PowerShell 5.1 turns accented letters into question marks in a pipe, with no message. A warning is added. No case can show it; tried by hand in 5.1 and 7.6.6. Only the names from `-g` are affected.
