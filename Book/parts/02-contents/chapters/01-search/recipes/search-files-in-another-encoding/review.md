<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: search-files-in-another-encoding

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.5: All Windows and common cases pass. Linux and macOS were not run.

## Findings

1. Truth, fixed: "any file that starts with a byte-order mark" was too wide. Automatic detection covers UTF-8 and UTF-16 marks only.
2. Platforms: the Linux and macOS cases use POSIX `printf` octal escapes, the Windows ones PowerShell. Only the Windows set has been run here.
