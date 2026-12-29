<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-compare-several-folders

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: two files had the same length, so the case on `-t 2` accepted either and did not prove that files are picked from more than one folder. The song is longer now, and both files and sizes are fixed.
2. Checked: the folder sizes stay loose on purpose. They may differ by file system; the order does not.

2026-12-27, preview.4: gdu's terminal screen is now ported, so the case `the-screen-is-not-ported` is removed (it hung) and the text says what `-n` is for. The screen itself is not tested.

2026-12-29, `-d` added. Fixed, Truth: the text and a case said that only Linux lists disks. snip 0.1.0-preview.6 has a macOS reader (Snip's `SystemMountedDisks`), so the refusal is Windows alone. The Linux and macOS case now asks for the column headings, not one word; it has not been run, so CI must confirm it. Accept, pending the author and that run.

Accepted by the author on 2026-12-29.
