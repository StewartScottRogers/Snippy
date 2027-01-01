<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-pass-names-with-spaces-safely

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Reader, fixed: the recipe called a pipe safe. In Windows PowerShell 5.1 it is not: a carriage return stays in each name and no file is found (run and seen). A paragraph says so.
2. Truth, fixed: the solution's claim spoke of one run, which its output cannot show. The claim now says what the case proves.
3. Truth, fixed: the case for a name typed without quotes matched only the first half. It now asks for a message on both.

## Review of 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against `REVIEW.md`; verified on Windows against Snip 0.1.0-preview.6. Linux and macOS not run in this review.

Added: `--strip-cwd-prefix`, four cases and a paragraph. `keep-the-dot` and `without-the-dot` fail if the option does nothing.

1. Fixed, truth (4): the hyphen's `./` was proved with `-X`, not with `--print0`. Added `a-hyphen-keeps-its-dot-in-print0`.

Snippy Lane Reviewer
