<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-convert-an-excel-sheet

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01. 15 of 15 cases that run on Windows pass against the pinned snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Truth (4), fixed: the Discussion said `--write-sheets` still prints the sheet `--sheet` names, with no case. Added `every-sheet-and-one-printed`.
2. Reader (6), fixed: the Discussion did not say what `export.xlsx` holds (ADR-0013, item 6). It does now.

The workbooks made by `run.sh` and by `run.ps1` are byte for byte the committed ones, and the bytes match `build/make_workbook.py`.

Snippy Lane Reviewer
