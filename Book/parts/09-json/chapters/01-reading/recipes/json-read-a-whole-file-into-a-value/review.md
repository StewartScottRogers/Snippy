<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-read-a-whole-file-into-a-value

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against snip 0.1.0-preview.6: 6 of 6 cases that run on Windows pass. Linux and macOS were not run in this review. Not yet accepted by the author.

## Findings

1. Truth, fixed: the repeated option and exit 2 had cases and no prose; `-f` was not explained. The missing-file case now checks the message, so it names the file `--rawfile` could not open.
2. Truth, fixed: a file with Windows line ends can leave a carriage return after `rtrimstr("\n")`. Said, with a case.
3. When not to use, fixed: `-R -s` also gives a file as one string, as the input. Said, with a case, and linked to json-read-plain-text-lines. It is not a duplicate: that recipe splits lines.

Accepted by the author on 2026-12-29.
