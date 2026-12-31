<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-read-columns-separated-by-spaces

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 15 of 15 cases pass.

## Findings

1. Truth, fixed: "pad with tabs ... stops with exit 1" was false for tabs alone, which exit 0 and make each line one field. Rewritten, with a case.
2. Truth, fixed: "a value with a space ... `snip` does not complain" held only when the heading has a space too; otherwise the exit code is 1. Rewritten, with a case.
3. Truth, fixed: a lone `-` is read as an empty value, which the recipe did not say. Said, with a case.
