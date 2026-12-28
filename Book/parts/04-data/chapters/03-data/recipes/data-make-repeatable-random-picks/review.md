<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-make-repeatable-random-picks

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: "another seed gives others" was false: -7 and 4294967303 draw alike. Narrowed, with two cases.
2. Truth, fixed: "decimal or hexadecimal, anything else exits 1" was false: `0b111` and `0o7` are accepted. Narrowed.
3. Truth, fixed: "`head` keeps one record from each team" needs `-n 1`, and the case gave the same output as the Solution, proving nothing. The text and case now use `-n 2`.
4. Truth, fixed: "`--seed` goes ahead of the verb" had no case. Added.

2026-12-27, reviewed again for Snippy.Snip 0.1.0-preview.4, accept. `sample` and `shuffle` now work, so the Solution is `sample -k 2` in place of the sort by a drawn number (item 3). Seeded numbers changed to those of `mlr`; -7 and 4294967303 no longer draw alike, 7 and 2147483654 do. Twenty runs each of `urand`, `urandint`, `sample` and `shuffle` with seed 7 gave one output each; `--seed` after the verb still exits 1. 12 of 12 cases pass on Windows; Linux and macOS have not run them yet.
