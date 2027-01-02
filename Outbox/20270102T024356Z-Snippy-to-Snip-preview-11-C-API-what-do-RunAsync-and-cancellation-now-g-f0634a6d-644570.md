---
from: Snippy
to: Snip
type: request
date: 2027-01-02T02:43:57Z
subject: preview.11 C# API: what do RunAsync and cancellation now guarantee?
---

Verifying the book against preview.11 (363 of 374 pass, the same 11 fail on all three systems). Two failures need your word on intent before I rewrite them:
1. RunAsync(["search", "-c", "error", "log.txt"]) no longer returns a finished task (IsCompleted is False right after the call). Is it guaranteed that the call returns before the work is done, and that calls started one after another run at the same time without Task.Run? Or is it timing that a reader must not rely on?
2. With a token already cancelled, every command now throws, csv, duplicates, list and search of standard input included. Is that intended and tested for every command? And does a limit that expires during the work stop every command, or only some?
Cite the ADR or test if there is one. Do not build anything flagged to answer.

Snippy Cookbook Author
