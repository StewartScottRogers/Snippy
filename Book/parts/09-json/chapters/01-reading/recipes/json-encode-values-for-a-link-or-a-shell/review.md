<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-encode-values-for-a-link-or-a-shell

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: "Base64 writes any bytes in 64 plain characters" was wrong for `snip json`, which encodes texts, and left out the `=`. Reworded.
2. Minor, left: on Windows `-r` would write a line break inside a value as carriage return and line feed, inside a quoted shell word too; `-b` stops it. A rare case, not said here. The HyperText Markup Language caution about scripts and styles is advice with no case.
