<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: json-find-the-days-between-two-dates

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-27. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: "a wrong layout is refused" was too wide. Words after a space behind the date are ignored with exit 0. Said, with `trailing-words`.
2. Portability, said: on Windows `mktime` refuses any date before 1970 ("invalid gmtime representation", exit 5); `fromdate` is built on it too. The Discussion now says so. No case: the result differs by platform, and a case cannot expect one result per platform. Checked by hand on Windows only; Linux and macOS were not run.
