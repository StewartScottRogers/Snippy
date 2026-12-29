# Review: csharp-turn-a-failure-into-an-exception

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `--sort path` did nothing for a program that only counts lines. Removed (item 3).
2. That `--` keeps a pattern from being read as an option had no case; added (item 4).

Second pass (2026-12-29), every sentence checked against a case or a citation:

- "Which codes mean failure depends on the command" now has a case, and the text gives the example.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
