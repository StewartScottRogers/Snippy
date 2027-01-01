<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-files-not-changed-for-a-year

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Fixed, truth (5): the prose said to add `--hidden` before treating the list as complete, but ignored files are missing as well. It now names `--no-ignore` too, with cases.
2. Fixed, truth (4): that a folder has a modification time of its own had no case. Added, with `--changed-within 1y`.

## Review of the extension, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. Verified on Windows against the pinned packages: 12 of 12 cases that run there pass. Linux and macOS have not been run.

Two years: no findings. Wanted job 8 stays part (access-time).

Snippy Lane Reviewer

## Review of the audit changes, 2027-01-01

Verdict: accept (minor finding, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. 12 of 12 cases that run on Windows pass against the pinned snip 0.1.0-preview.6. Linux and macOS have not been run.

Fixed by the reviewer, truth (4): the audit replaced the `2y` case with a `30y` one, but the Discussion still said what `2y` does. It now says `30y`.

Snippy Lane Reviewer
