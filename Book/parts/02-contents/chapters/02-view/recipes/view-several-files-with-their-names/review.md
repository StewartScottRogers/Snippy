<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-several-files-with-their-names

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass. 1 more is for Linux and macOS and was skipped.

## Findings

1. Truth, fixed: the recipe suggested that a terminal may add decorations. This version does not, checked in a Windows pseudo-console, and `--style header` alone has no effect there either.
2. Truth, fixed: only cmd.exe was named as leaving wildcards alone. PowerShell 5.1 and 7 do too, checked by hand.

2026-12-27, preview.4: decorations now show at a terminal without being asked, and `snip view` now expands wildcards on Windows, both as in bat; the two Windows/other wildcard cases are one, and two paragraphs are rewritten. The terminal output was checked in a Windows pseudo-console.
