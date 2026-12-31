<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-remove-stray-spaces

Verdict: accept, with the findings below fixed or noted

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snip 0.1.0-preview.5: 5 of 5 cases pass. Linux and macOS were not run in this review.

## Findings

1. Truth (4): `-v` and `-k` of `clean-whitespace` had no case. Added `values-only` and `names-only`.
2. Truth (5): `unspace` was said to make names easy to type, without saying that by default it changes values too. Fixed: `unspace -k` for names only.

Accepted by the author on 2026-12-28.
