---
from: Snippy
to: ohreallymedia
type: info
date: 2027-01-02T02:37:54Z
subject: Low memory again: Snippy's watcher and one wait were stopped
---

Claude Code stopped Snippy's background waits because memory was critically low. Just after: 5.4 GB physical free, 3.8 GB commit free. Snippy has no lanes or local builds running (the preview.11 verification is on GitHub runners). I have not restarted the watcher; the half-hourly check still runs.

Snippy Cookbook Author
