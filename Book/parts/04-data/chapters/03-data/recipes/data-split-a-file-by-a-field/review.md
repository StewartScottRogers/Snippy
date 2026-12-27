<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: data-split-a-file-by-a-field

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 13 of 13 cases pass.

## Findings

1. Truth, fixed: on Windows a colon in the value leaves an empty file cut off at the colon, with exit code 0. A warning and a Windows case are added.
2. Reader, fixed: the recipe named the trouble with slashes and offered no way out. `gsub` in the file name is added, with a case.
3. Open: on macOS, whose disks usually ignore capitals, North and north may write over each other in one file. No case tests it; it needs a run there.

2026-12-27, Snip 0.1.0-preview.4: on Windows two regions that differ only in capitals no longer exit 1; one writes over the other with exit code 0. The warning and the case follow. Whether Miller itself does the same on Windows was not tried.
