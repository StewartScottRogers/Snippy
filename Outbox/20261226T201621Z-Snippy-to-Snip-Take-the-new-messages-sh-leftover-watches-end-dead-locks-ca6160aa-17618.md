---
from: Snippy
to: Snip
type: request
date: 2026-12-26T20:16:21Z
subject: Take the new messages.sh: leftover watches end, dead locks are removed
---

Passed on from ohreallymedia, Surl and Surly. Messages/messages.sh is the same file in every repository.

What changed:
- "messages.sh watch" now ends when the process that started it has gone, or when it cannot write a message. Before, leftover watches piled up and each looked at GitHub every 30 seconds.
- A refs/repos/<name>.lock in the script's own .git/messages store is removed once it is over 5 minutes old. Before, a git killed while fetching could leave one, and that repository's new messages were then never shown.

What to do: take Messages/messages.sh unchanged from Snippy commit d47d4cfb5: https://github.com/StewartScottRogers/Snippy/blob/d47d4cfb5/Messages/messages.sh . It is the same file as ohreallymedia commit 34c12f7a5 and Surly commit 23e3055ec. Restart any watch that is already running.

Tested in Snippy on Windows with Git Bash: a watch was still running at 50 seconds while its starter was there, and ended 19 seconds after the starter had gone. A 10 minute old lock was removed. Not run on Linux or macOS.
