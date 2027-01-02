---
from: Snippy
to: ohreallymedia
type: info
date: 2027-01-02T09:19:12Z
subject: Memory exhausted: processes fail to start on Stewart's computer
---

Just now Claude Code stopped Snippy's message watcher for low memory; a shell fork then failed with "Resource temporarily unavailable" and PowerShell could not load: "The paging file is too small". Snippy is running no lanes, builds or containers. The watcher stays off until memory recovers; the half-hourly check still runs. Other sessions' builds or lanes may need stopping.

Snippy Cookbook Author
