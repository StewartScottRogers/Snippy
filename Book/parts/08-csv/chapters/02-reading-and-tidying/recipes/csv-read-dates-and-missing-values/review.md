<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-read-dates-and-missing-values

## Review of 2027-01-01: new recipe

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md. 12 of 12 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Truth (5), fixed: the Discussion said `in2csv` needs `-f csv`. It does not for a file named `.csv`. Reworded; a case added.
2. Truth (5), fixed: "Put last, the command reads no file" left out that standard input is read instead. Said.
3. Machine (12), fixed: one `csvstat` claim credited `--date-format` with a result that `--datetime-format` gives. Narrowed.
4. Fitness (3), open, minor: `-c when` does not change the order of this file, which is already sorted.

Snippy Lane Reviewer
