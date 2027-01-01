<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-see-what-is-mounted

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2027-01-01. Verified on Windows against Snippy.Snip 0.1.0-preview.6, with `lint.py` clean and the reader scripts right in PowerShell 7 and Windows PowerShell. Linux and macOS have not run it; platform behaviour was checked only by reading the preview.6 source of Snip.

## Findings

1. Added cases for the claims with none: the note in a listing without `-d`, in a tree, and none on a Windows drive.
2. Fixed: the file one case uses moved into that case, out of the Solution.
3. `--mounts` fails if ignored on Linux (`the-type`). The two new cases that list `/` have not run anywhere.

Snippy Lane Reviewer
