# Review: csharp-rank-choices-with-fuzzy

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. Typed letters were read as search operators: `!apple` returned everything but apples. The program now passes `--no-extended`, with a case (items 1, 4).
2. `best first` was not proven, since the input order already gave the answer. The choices are now in an order the ranking has to change.
3. The claim that preview.6 reads an empty string as no input and looks at files is false for `fuzzy` through the API: it gives an empty list (probed, with matching files in the folder). `empty.cs` passes `""`, with a file there that would show if it did (item 5).
4. Added the case rule for capitals, with a case, and that a choice must hold no line break.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
