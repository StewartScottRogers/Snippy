<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-symbolic-links

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Reader, fixed: Discussion now says what a reader without the rights to make links sees: only `current` in the list.
2. Reader, fixed: `mklink` is not a command in PowerShell, and `ln -s` in Git Bash makes a copy, so the list is empty there (both run and seen). A paragraph covers them.
3. Truth, fixed: "no listing marks" a hard link was wrong, since the long listing can show a link count on Linux and macOS.
4. Checked by reading: a second run of `run.sh` passes, because each setup line ends in `|| cd .`.

2026-12-27, preview.4: `-L` is now ported, with two cases, one of them for finding broken links; `snip disk` no longer marks a junction on Windows, so that claim is narrowed and `snip list -l` is named for it.
