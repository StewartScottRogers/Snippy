<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-change-a-value

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: the rest of the document was said to keep its values. `1e2` is printed as `1E+2`, and a field named twice loses its first value. Said, with a case that also shows a long id keeping its digits.
2. Truth, fixed: `|=` with arithmetic rounds a long number. A warning and a case are added.
3. Not a case: that the shell empties a file named on both sides of `>`, and that Windows PowerShell 5.1 writes UTF-16. Both were seen here: `snip json` exits 5 on the UTF-16 file. On Windows, naming the input as the output gives an error and exit 2, but the file is empty all the same.
4. Overlap, for the author: the paragraph on `select` is the subject of json-change-many-values-at-once. It is kept to one sentence and a link.
