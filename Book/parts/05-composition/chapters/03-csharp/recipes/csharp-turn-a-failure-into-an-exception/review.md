# Review: csharp-turn-a-failure-into-an-exception

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `--sort path` did nothing for a program that only counts lines. Removed (item 3).
2. That `--` keeps a pattern from being read as an option had no case; added (item 4).

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
