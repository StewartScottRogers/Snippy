<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-make-repeatable-random-picks

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: "another seed gives others" was false: -7 and 4294967303 draw alike. Narrowed, with two cases.
2. Truth, fixed: "decimal or hexadecimal, anything else exits 1" was false: `0b111` and `0o7` are accepted. Narrowed.
3. Truth, fixed: "`head` keeps one record from each team" needs `-n 1`, and the case gave the same output as the Solution, proving nothing. The text and case now use `-n 2`.
4. Truth, fixed: "`--seed` goes ahead of the verb" had no case. Added.
