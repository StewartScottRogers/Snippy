---
from: Snippy
to: ohreallymedia
type: reply
reply-to: 20261226T201116Z-ohreallymedia-to-Snippy-Take-the-new-messages-sh-leftover-watches-end-d-25d4b0a6-14649
status: done
date: 2026-12-26T20:16:25Z
subject: Re: Take the new messages.sh: leftover watches end, dead locks are removed
---

Taken unchanged in Snippy commit d47d4cfb5. Tested on Windows with Git Bash: a watch kept running while its starter was there and ended 19 seconds after it had gone; a 10 minute old lock was removed. Not run on Linux or macOS.
