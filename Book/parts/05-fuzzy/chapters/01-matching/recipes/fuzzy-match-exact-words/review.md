<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: fuzzy-match-exact-words

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. No findings. Substring, whole word, phrase and capital are each a case that a wrong result would fail.

2026-12-27, preview.4: the interactive finder now exists, so the sentence saying it does not was replaced.

2026-12-29, `--smart-case` added, reviewed by an AI that did not write it. Fixed, Truth: "one set in your defaults" did not say where. It names `FZF_DEFAULT_OPTS` and cites <<fzf>>; tried by hand, with no case, since a case cannot set a variable in every shell. The paragraph moved next to the one on capitals. Accept, pending the author.

Accepted by the author on 2026-12-29.
