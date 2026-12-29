# Review: csharp-stop-a-command-that-takes-too-long

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. Not every command looks at the token: `csv`, `duplicates` and `list` run to the end with a cancelled one (probed). Said, with a case for `csv` (items 5, 13).
2. The program returned 3 for a time-out, which is what `json` returns for a bad filter. Now 124.
3. The limit was 2 seconds; now 5, so a slow computer does not fail an honest filter. A failed filter's message is written, and `--` comes before it.
4. Probed that a cancelled `json` stops using the processor; it does not run on behind the caller.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
