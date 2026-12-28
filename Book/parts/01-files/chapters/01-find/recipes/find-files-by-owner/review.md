<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-files-by-owner

Verdict: accept

Reviewed by an AI that did not write it, against all 14 items of REVIEW.md, on 2026-12-28. Verified on Windows against Snippy.Snip 0.1.0-preview.4: 1 of 1 cases pass. 7 more are for Linux and macOS and were skipped. The Linux cases were also run by hand in a .NET software development kit container with the same package, and pass. macOS waits for CI.

## Findings

1. Truth, fixed: `!` inside double quotation marks is history expansion in an interactive shell, and `"!$(id -u)"` pasted into bash would not do what the page says. The prose and the cases use single quotation marks around the `!`.
2. Platform, fixed in prose: the Solution works only on Linux and macOS; the Discussion now says it fails on Windows, that the refusal is the one claim checked there, and that run.ps1 is for PowerShell on Linux or macOS. No tooling change: the merged CI record says "verified on windows, linux, macos" only when each platform passed the claims that apply to it. A local build says "on windows" under a Solution it skipped; that text is never published.
3. Truth, fixed: exit code 1 was listed with no case; removed. A group by name had no case; added.
4. Portability, fixed: the fixture run.log is ignored by the repository's .gitignore; renamed run.md.
5. Open: run.ps1 has not been run under PowerShell on Linux or macOS. The group cases are Linux only, as macOS gives a new file its folder's group.
