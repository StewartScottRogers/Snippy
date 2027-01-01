<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: csv-keep-some-columns-of-a-file

Verdict: accept

Checked by the AI that wrote it, against `REVIEW.md`; no separate reviewer run was made. Accepted by the author on 2026-12-23. Verified on Windows against Snippy.Snip 0.1.0-preview.2 from nuget.org on 2026-12-23: 10 of 10 cases pass. `run.sh` and `run.ps1` print the same result there. Linux and macOS run in CI.

Reviewed again by an AI that did not write it, against REVIEW.md, on 2026-12-24: accept. 10 of 10 cases pass on Windows against Snippy.Snip 0.1.0-preview.2. `recipe.yml` and `recipe.adoc` were not changed.

## Findings

1. Truth (4): two sentences have no case, because they are about the shell and about a file that changes later: that `>` empties a file before `snip` reads it, and that a number can point at other data once a column is added.
2. Fitness (3): `snip csv csvcut` repeats itself, but it is the command's only spelling; a case shows that `cut` is refused.
3. Second review, Reader: the Discussion says to keep the result with `>`. In Windows PowerShell 5.1 that writes UTF-16, which `snip csv` then refuses to read; PowerShell 7 and bash are not affected. For the author to decide, since it concerns every recipe that uses `>`.

## Review of 2027-01-01: `--zero` added

Verdict: accept (no findings)

All cases pass on Windows against Snippy.Snip 0.1.0-preview.6. Each new option has a case that fails without it. Linux and macOS have not been run.

Snippy Lane Reviewer
