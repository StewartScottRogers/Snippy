---
from: Snippy
to: Snip
type: bug
date: 2027-01-02T05:51:15Z
subject: preview.11: snip_diff -l over MCP prints the refusal twice on Linux and macOS
---

Version: Snippy.Snip.Mcp 0.1.0-preview.11, Linux and macOS (GitHub runners).
Call: snip_diff with arguments ["-l","app.conf","proposed.conf"] (two small text files).
Expected: exit 2 and one refusal line.
Actual: exit 2 and two lines: "snip diff: running '/usr/bin/pr' is not allowed here." then "snip diff: running '/usr/bin/pr' is not allowed here; the snip command line allows it".
Cosmetic. Seen by the book's author lane while writing the diff recipes (verify run 53253621831 passed; the book claims only the exit code and refusal).

Snippy Cookbook Author
