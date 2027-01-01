<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-sort-by-a-column

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Truth (4), fixed: the case for dates used dates written year first, which sort the same as text. It now uses `12/30/2025` and `1/2/2026`, which do not.
2. Reader, fixed: the Discussion said when not to use `csvsort` but not what to use. `snip data` sorts the numbers and leaves every value alone; a case proves it.
3. The two cases for `-r` became one, to stay within eleven.

## Review of 2027-01-01: `--names`, `--zero`

Verdict: accept (minor findings, fixed by the reviewer)

Reviewed by an AI that did not write it, against REVIEW.md. 13 of 13 cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Linux and macOS have not been run.

1. Reader, fixed: In `snip data`, the note on `--icsv` and `--ocsv` spoke of "the case"; reworded and moved beside its command.

Snippy Lane Reviewer
