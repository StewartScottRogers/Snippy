# The line

One command at a time (ADR-0012). Keep this file true: the scoreboard reads the four fields below.

- Command: diff
- Stage: 5, release, incomplete. nuget.org lists Snippy.Snip.win-x64 preview.10 (2027-01-01), but not Snippy.Snip.win-arm64 or Snippy.Snip.Api at preview.9 or preview.10. The book stays on preview.6
- Waiting on: Snip to release the preview Stewart approved, with its fix for the Defender detection (proven on a runner, BL-1045), once CI passes; then nuget.org to list all the packages (BL-1042, likely the same cause, not proven)
- Waiting on the author: nothing
