# The line

One command at a time (ADR-0012). Keep this file true: the scoreboard reads the four fields below.

- Command: diff
- Stage: 5, release, incomplete. nuget.org holds preview.9 of Snippy.Snip.win-x64, Snippy.Snip.win-arm64 and Snippy.Snip.Api without listing them; preview.10 (the same code) was published by a run that succeeded, and those three are not listed at it either. The book stays on preview.6
- Waiting on: the three missing packages to be listed on nuget.org (Snip BL-1042)
- Waiting on the author: submit the Defender detection to Microsoft as a false positive (Snip BL-1045), the likely cause of the listing fault
