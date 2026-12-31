<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-find-rows-missing-from-another-file

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: a wrong column in the first command also prints every customer and exits 0. The recipe spoke only of a missing file. A case is added.
2. Truth, fixed: in Windows PowerShell 5.1 accented letters do not survive the pipe, so such names would be reported as missing. A warning is added. It rests on a run by hand of the same pipe without `-i`, where München was not found; in PowerShell 7 it was. A case cannot show it, since cases do not run in PowerShell.
