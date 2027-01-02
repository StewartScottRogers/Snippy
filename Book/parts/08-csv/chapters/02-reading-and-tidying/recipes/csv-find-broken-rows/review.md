<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-find-broken-rows

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: a quotation mark left open can swallow the rest of the file and still exit 0. A warning and a case are added.
2. Truth (4), fixed: the case for `--omit-error-rows` looked for one of the two reports; it now looks for both.
3. Truth (4): that a sound file gives no report rests on the exit code, since a case cannot assert that standard error is empty.

## Review of 2027-01-01: the `csvclean` fixes and `-a`, `-l` added

Verdict: accept (minor findings, fixed by the reviewer)

All cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Each new option has a case that fails without it. Linux and macOS have not been run.

1. Truth (4), fixed: that `-a` also stops a join had no case. Added `join-and-every-check-stops`.
2. Truth, fixed: the crash is now called a fault, and neither the prose nor the case quotes its error text.
3. Machine (12), fixed: the `-a` case now asserts the length report as well as the empty column; the `-l` case no longer pins the report heading.

Snippy Lane Reviewer

## Review of the preview.11 changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

No findings.

That the join fault is csvkit's rests on the comparison in the editorial log (Snip BL-1053), not on a case.

Snippy Lane Reviewer
