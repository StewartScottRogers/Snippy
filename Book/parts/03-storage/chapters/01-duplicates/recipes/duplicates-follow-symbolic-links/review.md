<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-follow-symbolic-links

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of `REVIEW.md`, on 2026-12-28. Verified against Snippy.Snip 0.1.0-preview.4 on Windows: 11 of 11 cases pass. The same cases were also run on Linux, in a .NET SDK container, and passed; macOS has not run them.

## Findings

1. Fixed, truth (4): the case for `-e` accepted either name, so it did not show that the real file can be the one listed. With the link named first it now expects the real file.
2. Checked upstream: duff 0.5.2 and its current source refuse a followed link that leads to a folder, with `-H` as with `-L` (`stat_path`), although its help says both follow links to folders. `snip` does what the code does.
