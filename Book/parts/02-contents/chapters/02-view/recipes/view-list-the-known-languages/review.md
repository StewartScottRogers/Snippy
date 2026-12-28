<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-list-the-known-languages

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 11 of 11 cases pass. The Linux cases were also run by hand in a .NET software development kit container with the same package, and pass. macOS waits for CI.

## Findings

1. Reader, fixed: the sentence about --color=always did not say what it coloured; moved after the themes, with a case for a theme in a pipe.
2. Truth, fixed: an extension given to -l had no case; added.
3. Portability: the exact Rust line depends on bat's mapping rules; in Snip's table at c38683c4 the one for Rust (`*.ron`) applies on every platform.
