# The line

One command at a time (ADR-0012). Keep this file true: the scoreboard reads the four fields below.

- Command: diff
- Stage: 5, release, incomplete. nuget.org holds preview.9 of Snippy.Snip.win-x64, Snippy.Snip.win-arm64 and Snippy.Snip.Api without listing them; preview.10 (the same code) was published by a run that succeeded, and those three are not listed at it either. The book stays on preview.6
- Waiting on: the three missing packages to be listed on nuget.org
- Waiting on the author: check nuget.org for why the three packages are not listed

Stopped on 2027-01-01 (Stewart closed the factory): nothing half done. snip diff stays at stage 5, waiting as above. Next: when the three packages are listed, move the book to that preview (branch `repin-preview.9` holds the start for preview.9, not merged). Job-skill notes approved by the Chief of Staff are not started. This note is on the branch `close-factory-2027-01-01`, not merged.
