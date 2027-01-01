<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-highlight-a-file-as-a-language

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 13 of 13 cases pass. The Linux cases were also run by hand in a .NET software development kit container with the same package, and pass. macOS waits for CI.

## Findings

1. Truth, fixed: -m and the piped-input use of --file-name had no cases; added.

2026-12-29, themes and italics added, reviewed by an AI that did not write them. Fixed, Machine: the three cases expected 24-bit colour codes, which `snip view` writes only when `COLORTERM` asks for them, so they failed without it. They match either kind now. Fixed, Fitness: `notes.md` was made at the head of the Solution, which does not use it; each case makes its own. The theme paragraph moved above the closing one. Run on Windows only, with `COLORTERM` set and unset. Accept, pending the author.

Accepted by the author on 2026-12-29.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 17 of 17 cases that run there pass. Linux and macOS have not been run.

Colour from the extension: no findings.

Snippy Lane Reviewer
