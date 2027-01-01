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
