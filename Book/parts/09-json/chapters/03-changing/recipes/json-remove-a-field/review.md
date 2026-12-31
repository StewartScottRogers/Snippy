<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-remove-a-field

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: the check with `// empty` did not count a password that is `false`. It now uses `values`, which passes over `null` only. Said, with a case.
2. Fitness, fixed: the Problem is about sharing a file, and the recipe only printed one. How to save it is added, with a case.
3. Not a case: that the shell empties a file named on both sides of `>`, and that Windows PowerShell 5.1 writes UTF-16. Both were seen here: `snip json` exits 5 on the UTF-16 file. On Windows, naming the input as the output gives an error and exit 2, but the file is empty all the same.
