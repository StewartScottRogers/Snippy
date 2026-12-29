<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-read-a-log-with-damaged-records

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-29. Verified on Windows against snip 0.1.0-preview.6: 7 of 7 cases that run on Windows pass. Linux and macOS were not run in this review. Not yet accepted by the author.

## Findings

1. Truth, fixed: the text said a damaged record is dropped with a warning. In the Solution there is none. Both behaviours now have a case.
2. Truth, fixed: `--stream` does not print every value before the break; the `2` in the fixture is lost. Said.
3. Truth, fixed: on a log without separators `--seq` prints nothing and exits 0. Said, with a case.
4. Truth, fixed: the exit code 0 of `--stream-errors` was not in the text.
5. When not to use, fixed: points to json-read-one-record-per-line, whose `fromjson?` serves a log with a record on each line, and to json-read-a-large-file-piece-by-piece, which also uses `--stream`. Neither duplicates this one.

Accepted by the author on 2026-12-29.
