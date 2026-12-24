<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: duplicates-find-identical-files-under-a-folder

Verdict: accept

Checked by the AI that wrote it, against `REVIEW.md`; no separate reviewer run was made. Accepted by the author on 2026-12-23. Verified on Windows against Snippy.Snip 0.1.0-preview.2 from nuget.org on 2026-12-23: 10 of 10 cases pass. `run.sh` and `run.ps1` print the same result there. Linux and macOS run in CI.

## Findings

1. Truth (4): the order of the files in a group, and which one `-e` leaves out, are not promised; the cases accept any order.
2. Truth (4): that a resized or edited photo is not found follows from comparing contents. No case edits a photo.
3. Program: a missing folder exits 0, as duff does. The Discussion warns scripts about it.
4. Program: messages are labelled `duff`. The Discussion does not mention it.
