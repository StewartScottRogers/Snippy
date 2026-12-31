<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-choose-which-decorations-to-show

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 15 of 15 cases pass. The Linux cases were also run by hand in a .NET software development kit container with the same package, and pass. macOS waits for CI.

## Findings

1. Truth, fixed: -n and -p had no cases; added.
2. Truth, fixed: the reason for the equals sign was unclear (`full,-grid` does not start with a sign) and untested; rewritten with cases for both forms.
3. Truth, fixed: "never leaves them out everywhere" and "without it they are left out" overreached; at a terminal they are drawn, and -n draws in a pipe.
