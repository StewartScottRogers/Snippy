<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-choose-how-sizes-are-shown

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4: every case that applies passes on Windows and, in a Linux container, on Linux. macOS has not been run. The recipe has 9 cases.

## Findings

None.

2026-12-28, preview.5: digits are no longer grouped off Windows, as in eza; the claims allow both and the two systems have their own case.

## 2027-01-01

Verdict: accept. Added `-S` and `--blocksize`. Accepted with no fault found; the `--blocksize` cases run on Linux and macOS only, which have not run them. Verified on Windows against Snippy.Snip 0.1.0-preview.6, with `lint.py` clean and the reader scripts right in PowerShell 7 and Windows PowerShell. Linux and macOS have not run it; platform behaviour was checked only by reading the preview.6 source of Snip.

Snippy Lane Reviewer
