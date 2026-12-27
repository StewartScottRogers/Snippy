<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: agents-recognise-a-part-not-yet-ported

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: the text said that a spelling mistake exits 2, which holds for `snip find` and not for a verb of `snip data`, which exits 1. The case was there; the text now agrees with it.
2. Some thirty options of fd that are not ported were tried. All give the words `not yet ported`.

2026-12-27, Snip 0.1.0-preview.4: `--size`, `snip search` and the `split` verb are now ported, and `disk --show-disks` answers differently. The recipe uses other parts that are still missing. Cases and Discussion are rewritten and need a fresh review.
