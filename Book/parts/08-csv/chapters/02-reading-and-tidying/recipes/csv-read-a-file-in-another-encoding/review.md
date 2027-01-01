<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-read-a-file-in-another-encoding

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. 11 of 11 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

## Findings

1. Fitness (1), fixed: the Solution named `utf-16-le`. On a file that starts with a byte-order mark, as most UTF-16 exports do, that keeps the mark in the first column name. The Solution now names `utf-16`, which reads the file with or without one. A case keeps `utf-16-le`.
2. Truth (4), open: the behaviour with a byte-order mark has no case, because a fixture is UTF-8 text and cannot hold the bytes `FF FE`. Checked by hand on Windows. The prose makes no claim about it.
3. Machine (12), fixed: the error cases no longer pin the exception's class name, and the `ascii` case now asserts that the message suggests `-v`.

Snippy Lane Reviewer

## Review of 2027-01-01: `-e`, `-v`, `--add-bom`, `-t` for more tools

Verdict: accept (no findings)

Reviewed by an AI that did not write it, against REVIEW.md. 36 of 36 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

Snippy Lane Reviewer

## Review of the byte-order mark cases, 2027-01-01

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. 40 of 40 cases that run on Windows pass against the pinned snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Reader (10), fixed: the byte-order mark paragraph came between the file with no mark and the sentence about that file, so "here" read as `bom.txt`. Moved after it and split in two.
2. Reader (6), fixed: the Discussion did not say what `bom.txt` holds (ADR-0013, item 6). It does now.

This closes the open finding of the first review: the byte-order mark now has cases.

Snippy Lane Reviewer
