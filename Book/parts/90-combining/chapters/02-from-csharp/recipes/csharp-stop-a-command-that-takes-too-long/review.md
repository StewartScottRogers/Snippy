# Review: csharp-stop-a-command-that-takes-too-long

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. Not every command looks at the token: `csv`, `duplicates` and `list` run to the end with a cancelled one (probed). Said, with a case for `csv` (items 5, 13).
2. The program returned 3 for a time-out, which is what `json` returns for a bad filter. Now 124.
3. The limit was 2 seconds; now 5, so a slow computer does not fail an honest filter. A failed filter's message is written, and `--` comes before it.
4. Probed that a cancelled `json` stops using the processor; it does not run on behind the caller.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Every command was tried with a cancelled token, and `which.cs` holds the result (it replaces `ignored.cs`). `search` of standard input runs anyway, which the first pass missed.
- The text now says what that probe does and does not show. A limit expiring mid-run is cased for `json` only.
- That a stopped command's output is lost has a case.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept with minor findings, fixed by the reviewer

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

1. "One check covers them all" did not say which check. It now says one `catch`.

The limit during work is claimed for `json` only, as the cases prove. No case changed.

Snippy Lane Reviewer
