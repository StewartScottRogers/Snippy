<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-list-details-of-files-that-contain-text

Verdict: accept, with minor findings the reviewer fixed

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against Snippy.Snip 0.1.0-preview.6: 4 of 4 cases pass. Linux and macOS not run.

## Findings

1. Machine, fixed: with two files, size order and name order agreed, so the largest-first case passed with `-s` and `-r` both ignored. Added `src/tax.py`, so that the two size orders differ from name order and from its reverse.
2. Truth, no change: the Windows PowerShell 5.1 sentence has no case. Checked by hand: 5.1.26100 fails with a carriage return on each name; PowerShell 7.7.1 and cmd.exe find the files. 7.4 itself was not run.
3. For the author: the technique is that of `list-names-from-another-command`, with `search -l` as the source of names. Judged a different task, and linked.

Accepted by the author on 2026-12-29.
