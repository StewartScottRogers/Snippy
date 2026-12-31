<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: fuzzy-keep-the-original-order

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: the case for `-e` gave the same result without it. Two cases with a poor match in the list now show the difference.

2026-12-27, Snip 0.1.0-preview.4: `--tail` is now ignored with `+s` and `-f` unless `--sync` or `--tac` is given, as in fzf's streaming filter. Cases and text follow. The finder is no longer said to be missing.
