<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-mark-which-file-each-row-came-from

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: `-m rome.csv` also picks out the rows of `new-rome.csv`. A warning, the pattern `^rome` and two cases are added.
2. Truth, fixed: the sentence on backslashes had no case. One is added, for Windows only. PowerShell completes a file name with `.\` in front, so the reader is told of that too.
3. For the author: `-g`, `-n` and `--filenames` are also in csv-stack-files-with-the-same-columns. The overlap is planned, and this recipe goes further, but that one could be shortened.

2026-12-27, Snip 0.1.0-preview.4: on Windows a path written with a backslash is now labelled by the file name alone, as csvkit does. The warning is removed and the case follows.
