<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-convert-with-a-short-flag

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 14 of 14 cases pass.

## Findings

1. Truth, fixed: "the first letter has to match the file" was followed only by a failing example, but `--t2c` on a CSV file exits 0 and quotes each line as one value. Said, with a case.

2026-12-27, reviewed again for Snippy.Snip 0.1.0-preview.4, accept. `--c2y` now writes YAML; the refusal case and sentence were replaced. 14 of 14 cases pass on Windows.
