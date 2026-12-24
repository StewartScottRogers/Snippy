<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-check-that-a-file-is-valid

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 12 of 12 cases pass.

## Findings

1. Truth, fixed: `-e` exits 1 for a field that holds `false` or `null`, not only for one that is missing. Said, with a case for `false`.
2. Fitness, fixed: `&&` is an error in Windows PowerShell 5.1, and the recipe did not say what to use there. It names `$LASTEXITCODE`; that is about the shell, and has no case.
3. Program, for the author: a file with a byte that is not UTF-8 also passes, and the byte is printed as a replacement character. Fixtures are text, so no case can show it, and the Discussion leaves it out.
