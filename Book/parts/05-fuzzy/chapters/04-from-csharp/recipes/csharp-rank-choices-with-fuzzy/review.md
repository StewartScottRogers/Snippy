# Review: csharp-rank-choices-with-fuzzy

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. Typed letters were read as search operators: `!apple` returned everything but apples. The program now passes `--no-extended`, with a case (items 1, 4).
2. `best first` was not proven, since the input order already gave the answer. The choices are now in an order the ranking has to change.
3. The claim that preview.6 reads an empty string as no input and looks at files is false for `fuzzy` through the API: it gives an empty list (probed, with matching files in the folder). `empty.cs` passes `""`, with a file there that would show if it did (item 5).
4. Added the case rule for capitals, with a case, and that a choice must hold no line break.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Cases added for: letters in order, a small letter matching a capital, the `!`, `^` and space operators, and a choice holding a line break.
- "Nothing opens on screen" cannot be observed by a case; cut.
- `rank.cs` writes `StandardError`.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
