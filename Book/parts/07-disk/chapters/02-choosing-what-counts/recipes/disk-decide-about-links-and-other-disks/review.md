<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-decide-about-links-and-other-disks

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4 on Windows: 9 of 13 cases pass (4 for other platforms skipped). The same cases were also run on Linux, in a .NET SDK container, and passed; macOS has not run them.

## Findings

1. Fixed, reader: "the first links" did not say which; it now says the two links to files.
2. Checked upstream: gdu does not identify hard links on Windows (`pkg/analyze/dir_windows.go`), so counting them twice there is gdu's behaviour, though its README says hard links are counted once.
