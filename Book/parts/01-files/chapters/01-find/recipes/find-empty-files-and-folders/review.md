<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-empty-files-and-folders

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Fixed, fitness (1): the hidden file was named `.keep`, which the build writes as its folder only. A reader's `kept` would have been empty and listed, against the printed output. It is now `.placeholder`.
2. Fixed, reader: `mkdir` failed on a second run and stopped `run.sh`. Each line now ends in `|| cd .`, which works in cmd.exe and sh, and the Discussion explains it. `mkdir` still prints its complaint.
3. Fixed, truth (5): an empty file that an ignore file excludes is missing from the answer. Added with a case for `--no-ignore`.
