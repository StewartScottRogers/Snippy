<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-read-alternating-names-and-values

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 6 of 6 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (5): each run of extra spaces makes an empty word and shifts the pairs. Added `--repifs` and case `runs-of-spaces`.
2. Truth (5): `grep` matches a regular expression, not plain text. Fixed, including the case claim.
3. Truth (4): added `values-only` for `-a` and `json-output` for `--ojson`.

Accepted by the author on 2026-12-28.
