<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: fuzzy-combine-and-exclude-terms

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass. 1 more is for Linux and macOS and was skipped.

## Findings

1. Reader, kept: no single form of the query works everywhere. Between double quotes, interactive bash fails with "event not found"; in cmd.exe single quotes become part of the query, and the bar becomes a pipe. The printed form works in PowerShell 5.1 and 7, cmd.exe and scripts, and the Solution sentence tells bash and zsh users to change the quotes. zsh was not run.
2. Truth, fixed: single quotes now have a case for Linux and macOS and one for cmd.exe. The first is skipped on Windows; the same command passed by hand in Git Bash. PowerShell is said to take either.
3. Truth, fixed: the case for the caret passed with the caret ignored. It now uses `^web`, a word that four lines hold but none starts with.

2026-12-27, preview.4: the interactive finder now exists, so the sentence saying it does not was replaced.
