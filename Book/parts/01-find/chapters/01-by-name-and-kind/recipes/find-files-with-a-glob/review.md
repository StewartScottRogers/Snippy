<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-files-with-a-glob

Verdict: accept

Reviewed by an AI that did not write it, against `REVIEW.md`, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Fixed, fitness (1): the Problem gives `*.log`, which `.gitignore` often excludes, and the prose did not mention ignore files. Added with a case and a link.

2026-12-27, preview.4: a glob with a `/` is now refused with exit 1, as in fd, not answered with nothing; `--full-path` is now ported and has a case; the message for a broken glob changed.

## Review of 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against `REVIEW.md`; verified on Windows against Snip 0.1.0-preview.6. Linux and macOS not run in this review.

Added: `--regex`, two cases and a paragraph. `back-to-a-regular-expression` fails if `--regex` does nothing.

1. No findings.

Snippy Lane Reviewer
