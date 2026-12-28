<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-with-look-around

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.5: All cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: the advice to use double quotes fails for `(?<!x)` and `(?!x)` at an interactive `bash` or `zsh` prompt, where `!` is read as a history reference. The sentence now says so.
2. Truth, fixed: the sentence attributed the .NET engine to `snip`'s help, which `snip search --help` does not say. It now states the fact and cites the repository (ADR-0034 there). The refusal of an unbounded look-behind is also what ripgrep's PCRE2 does.
