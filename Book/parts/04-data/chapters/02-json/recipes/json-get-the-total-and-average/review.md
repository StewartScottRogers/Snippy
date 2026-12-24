<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-get-the-total-and-average

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: amounts stored as text were said to give no error. The Solution exits 5 on them; only a sum or a largest amount asked for alone goes wrong in silence. Said, with a case.
2. Reader, fixed: the conversion now keeps `values`, because `tonumber` exits 5 on a missing amount.
