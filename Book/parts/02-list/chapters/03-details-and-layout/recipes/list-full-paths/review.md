<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-full-paths

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. No fault found. The case where `--absolute` takes the folder for its value is the one a reader will meet.

## 2027-01-01

Verdict: accept. Added `--short-nix`. Accepted with no fault found; `short-store-names` fails if the option does nothing. Verified on Windows against Snippy.Snip 0.1.0-preview.6, with `lint.py` clean and the reader scripts right in PowerShell 7 and Windows PowerShell. Linux and macOS have not run it; platform behaviour was checked only by reading the preview.6 source of Snip.

Snippy Lane Reviewer
