<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: fuzzy-match-symbols-as-plain-text

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against snip 0.1.0-preview.6: 9 of 9 cases that run on Windows pass. Linux and macOS were not run in this review. Not yet accepted by the author.

## Findings

1. Truth, fixed: `--exact`, `$`, `'`, the space as an ordinary character and matching with letters in between had no case. Cases added.
2. Reader, fixed: at a bash or zsh prompt `"!important"` is taken for a history command. The Solution says to use single quotes, with a case for them; the history expansion itself is about the shell and has no case.
3. When not to use, fixed: points to fuzzy-combine-and-exclude-terms.
4. Checked: fuzzy-match-exact-words uses `+x` for a phrase with a space. The problem here is a different one, and it is not a duplicate.

Accepted by the author on 2026-12-29.
