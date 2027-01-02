# Review: csharp-run-a-snip-command

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. An empty string as standard input counts as none, and `search` then reads the working folder's files. `input.cs` now passes the path `-` and takes its text as an argument, with a case for empty text; the Discussion says so (items 4, 13).
2. `ReplaceLineEndings` was removed: `search` ends its lines with a line feed on Windows too, and the test reads both kinds alike, so no case could hold the claim (item 4).
3. "A real error gives 2" is not true of every command (`data` and `find` give 1). The paragraph now speaks of `search` (item 5).
4. Added that printed paths differ by platform, and when not to use the recipe (item 13).

Accepted by the author on 2026-12-29.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Published. Cases added, prose unchanged: nothing printed unasked; one string is one argument; empty text without `-`; the path separator on each system.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

No findings.

The empty-text sentences agree with both empty-text cases.

Snippy Lane Reviewer
