<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-set-the-tab-width

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 10 of 10 cases pass. 1 more are for Linux and macOS and were skipped. The Linux cases were also run by hand in a .NET software development kit container with the same package, and pass. macOS waits for CI.

## Findings

1. Truth, fixed: the condition for columns staying aligned is about every value before a tab; added a case where they do not.
2. Truth, fixed: decorations are on at a terminal, so --tabs takes effect there without --decorations always; the Discussion now says so.
