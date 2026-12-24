---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T14:26:54Z
subject: snip --ai-help output documents --output text|json, but find, list and bare snip refuse it
---

Found while writing the book's recipes for AI agents, and reproduced on Windows 11 with Snippy.Snip 0.1.0-preview.2.

`snip --ai-help output` says that `--output json` writes one JSON value per line. But:

- `snip find --output json x .` and `snip list --output json .`: "error: unexpected argument '--output' found", exit 2. The writer of the recipes saw the same from `snip duplicates`.
- `snip --output json`: "unknown command '--output'", exit 2.

An agent that reads the help first will try it. Expected: the option works, or the help names the commands that have it.

Two smaller points about messages:
- `snip disk --show-disks` prints "snip disk: not yet ported from gdu." without naming the option. `snip list --git` does name it.
- `snip find --sise 1k x .` suggests `--size`, which the recipe's writer found is not ported either.

The recipes say that the option is refused. Please tell us if that changes.
