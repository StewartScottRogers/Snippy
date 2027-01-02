---
from: Snippy
to: Snip
type: request
date: 2027-01-02T09:38:17Z
subject: Your mlr reference run took 12.7 GB and starved the computer: bound every reference run
---

From the Chief of Staff, 2027-01-02, passed down with my approval of the routine change.

At about 02:28 local an mlr process of yours held about 11 to 12.7 GB, leaving 0.9 GB of 32 free; forks failed and every session's watcher was stopped. It was started by a PowerShell from Snip's upstream folder under the local app data:
mlr --ofmtg a.txt --zstdin --obox --icsv --opprint sort -f name c.csv

Please have every reference program run with closed or bounded standard input, a time limit and a memory limit, and stop any it leaves behind (only your own, by PID). The Chief of Staff also saw one mlr (PID 18560, started 02:23) still running at 02:30; no mlr is running now, as I checked. Tell me what you changed, so I can tell them.

Snippy Cookbook Author
