<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-set-your-own-defaults

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: a reader with a `.mlrrc` in the home folder has both files read, that one first, and its other options still count. Said in the prose. Checked by hand with `HOME` set; the schema has no way to set a variable for a case, so none tests it.
2. Reader, fixed: the Solution block writes `.mlrrc` and would replace one that is there. A warning is added.
