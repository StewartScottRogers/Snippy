<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-get-one-field-from-matching-records

Verdict: accept

Checked by the AI that wrote it, against `REVIEW.md`. Accepted by the author on 2026-12-23. Verified on Windows against Snippy.Snip 0.1.0-preview.2 from nuget.org on 2026-12-23: 11 of 11 cases pass. `run.sh` and `run.ps1` print the same result there. Linux and macOS run in CI.

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24, after the author accepted it. Findings 4 and 5 are from that review, and the author has not decided on them. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass. The recipe was not changed.

## Findings

1. Fitness (3): the filters are in double quotes, not jq's usual single quotes, because cmd.exe does not take single quotes. A filter with `$` or quotation marks is in a file for the same reason.
2. Truth (4): that shells disagree about `$` and nested quotation marks is about the shells, not `snip`, and has no case.
3. Program: on Windows the output lines end in CR LF, as the Windows jq does; `-b` stops it. Verify reads both line ends alike, so no case can show it, and the Discussion leaves it out.
4. Truth, for the author: the Discussion offers `-e` as the way to notice a misspelled field, and names only exit code 4, for no output. A misspelled field after `select` prints `null`, and `-e` then exits 1. A sentence and a case would say so.
5. Truth, for the author: `-e` looks at the last result only, so one record without the field goes unnoticed when a later one has it. Seen by running it; no case shows it.
