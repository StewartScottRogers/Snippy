# Review: csharp-read-search-matches

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A line or path that is not valid UTF-8 threw `KeyNotFoundException`, though the Discussion said to handle it. `TextOf` now reads `text` or `bytes`. Probed that preview.6 sends `bytes`; no case, since a fixture cannot hold such bytes (item 4).
2. A bad pattern gave exit 2 and no message. The program writes `StandardError`, with a case. `--` now comes before the pattern.
3. A message comes for each matching line, not each match, and only files with a match begin one. The claim that a failed search has only summary messages was not tested, and is gone (item 5).

Second pass (2026-12-29), every sentence checked against a case or a citation:

- The `bytes` form had no case: `bytes.cs` writes a line that is not UTF-8, and two cases check the message and what the program prints (item 1 above, closed).
- A path that is not UTF-8 cannot be made on Windows or macOS; "or path" is cut.
- The list of messages has a case.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
