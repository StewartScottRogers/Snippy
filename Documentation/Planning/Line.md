# The line

One command at a time (ADR-0012). Keep this file true: the scoreboard reads the four fields below.

- Command: diff
- Stage: 5, release, incomplete. nuget.org lists all the packages at v0.1.0-preview.11 (2027-01-02 UTC). The book stays on preview.6 until the re-pin is proven (branch `repin-preview.11`)
- Waiting on: GitHub runs that verify every recipe against preview.11 on three systems and prove the Windows install with Defender on
- Waiting on the author: fix what those runs find, then merge the re-pin
