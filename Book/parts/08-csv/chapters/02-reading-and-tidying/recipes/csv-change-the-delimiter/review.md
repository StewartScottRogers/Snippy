<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-change-the-delimiter

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Reader (10), fixed: "Two exit 1" was too short to be understood; it now says what is given to `-d`.
2. Truth (4): that most shells end a command at a bare semicolon is about the shell and has no case. cmd.exe does not.

## Review of 2027-01-01: `-d` and `-t` of `csvcut`, `csvgrep` and `csvclean` added

Verdict: accept (no findings)

All cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Each new option has a case that fails without it. Linux and macOS have not been run.

Snippy Lane Reviewer

## Review of 2027-01-01: `-d`, `-t`, `-y` for more tools

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md. 33 of 33 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Truth (4), fixed: that `csvstack` and `csvformat` never guess the delimiter had no case. Two added.
2. Reader, fixed: a sentence that described the test ("asked for something short") is reworded.

Snippy Lane Reviewer
