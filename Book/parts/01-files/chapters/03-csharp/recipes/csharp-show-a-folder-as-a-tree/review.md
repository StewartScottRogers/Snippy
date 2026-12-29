# Review: csharp-show-a-folder-as-a-tree

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. The preview.6 claim about `list` with no path had no case. Confirmed by probe (exit 0, nothing written) and added `nopath.cs` (item 4).
2. Hidden files are left out; added, with a fixture. `-a` is cited, not tested (item 13).
3. `tree.cs` now takes the folder as an argument, so the missing-folder case runs the program the reader sees; `missing.cs` is gone.

The advice about UTF-8 on the Windows console has no case.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
