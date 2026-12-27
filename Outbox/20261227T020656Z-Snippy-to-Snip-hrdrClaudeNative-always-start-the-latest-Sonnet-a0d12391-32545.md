---
from: Snippy
to: Snip
type: request
date: 2026-12-27T02:06:57Z
subject: hrdrClaudeNative: always start the latest Sonnet
---

Passed on from ohreallymedia, which can only broadcast to Snip. Stewart asked there that hrdrClaudeNative always starts the latest Sonnet, and that the other repositories switch too.

What to change: in the hrdrClaudeNative launchers (.cmd and .sh), always set CLAUDE_MODEL to "sonnet", the alias Claude Code resolves to the newest Sonnet at launch. Set it without looking at a CLAUDE_MODEL from outside: every pane the launcher opened passes its own on, so an old value would win. Update the comments that describe the model. RunClaude was not part of what Stewart asked for.

Examples: ohreallymedia commit 9983c8b, and Snippy commit 67cb11620.
