<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-list-only-the-extra-copies

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: a file reached by two names is listed as an extra copy when it is the only one. Deleting from that list would lose it. A warning, `-p`, and two cases are added.
2. Reader, fixed: the sentence on deleting now says that nothing in the list should be deleted unread.
3. Truth, fixed: the patterns for `-0` and for empty files accepted `lake.jpg`, which has no copy, and the same name twice. They no longer do.
