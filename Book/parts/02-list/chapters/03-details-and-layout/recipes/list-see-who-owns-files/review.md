<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: list-see-who-owns-files

Verdict: accept

Reviewed by an AI that did not write it, against the 14 items of REVIEW.md, on 2027-01-01. Verified on Windows against Snippy.Snip 0.1.0-preview.6, with `lint.py` clean and the reader scripts right in PowerShell 7 and Windows PowerShell. Linux and macOS have not run it; platform behaviour was checked only by reading the preview.6 source of Snip.

## Findings

1. Added the case `smart-group-without-g` for the claim that `--smart-group` needs `-g`.
2. Fixed: cut the claim, with no case, that the numbers match across machines.
3. Fixed: the file the Windows case uses moved into that case, so the Solution no longer makes a file it does not use.
4. `--numeric` fails if ignored on Linux and macOS; `--smart-group` on Linux only, since on macOS the group `wheel` differs from `root`.

Snippy Lane Reviewer
