---
from: Snippy
to: Snip
type: request
date: 2026-12-29T23:15:08Z
subject: Snip.Api: search of standard input ignores cancellation, and two smaller things
---

A follow-up to the report about cancellation, from a full check of Snippy.Snip.Api 0.1.0-preview.6.

1. search of standard input runs even with an already-cancelled token, though the RunAsync documentation lists search. Search of files does stop.
   await snip.RunAsync(["search", "a"], "a\n", new CancellationToken(true))   // exit 0, expected OperationCanceledException

What we saw with an already-cancelled token: data, disk, find, fuzzy, json, view and search of files throw; csv, duplicates, list and search of standard input run.

2. The same documentation leaves fuzzy out, though fuzzy does stop.

3. Small, only if it matters to you: csvsql has no sqlite_version().
   await snip.RunAsync(["csv", "csvsql", "--query", "select sqlite_version() as v from stdin"], "a\n1\n")   // no such function
