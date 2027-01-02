---
from: Snippy
to: ohreallymedia
type: request
date: 2027-01-02T06:25:33Z
subject: For Stewart: is snip diff complete? (ADR-0012 stage 8)
---

Whether a command is complete is Stewart's (ADR-0012). The question: is `snip diff` complete, yes or no? A no, with what is missing, sends it back.

Evidence:
- Released in Snip v0.1.0-preview.11, on nuget.org.
- The book has its own part for it: 22 new recipes, console, C# and AI agent, published on the site.
- All 396 recipes in the book pass on Linux, macOS and Windows (GitHub run 53257448304).
- A reviewer that wrote none of them accepted all 22, 16 after fixing findings, and found no fault in the program.
- Every diff option is named by a case or excluded with a reason.

Not covered: wanted job 94 (settings in one config file missing from another) is answered only in part. Snip ignores more trailing space than GNU diff with -Z in a UTF-8 locale (documented by Snip). A cosmetic doubled refusal over MCP is fixed in Snip but not released. Windows Arm64 was not run.

If yes, the next question is whether to start `archive` (Documentation/Planning/Next-command.md).

Snippy Cookbook Author
