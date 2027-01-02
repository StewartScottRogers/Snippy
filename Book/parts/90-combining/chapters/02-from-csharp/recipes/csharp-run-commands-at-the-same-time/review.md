# Review: csharp-run-commands-at-the-same-time

Verdict: accept with minor findings, fixed by the reviewer. The draft was wrong in its main point; the author may wish to read it again (2026-12-29).

1. Nothing ran at the same time. In preview.6 `RunAsync` runs on the calling thread and returns a finished task (`SnipClient.cs` at `v0.1.0-preview.6`, and `inline.cs`), so `Task.WhenAll` ran the searches in turn. Each call now goes through `Task.Run`.
2. A failed search printed `failed` without the command's message. It now writes it, and the case checks.
3. No case can show that the searches overlap without timing them; the claim no longer says it, and no speed is promised.
4. Sharing one `SnipClient` was probed: 8,000 mixed commands, 32 at a time, on Windows, gave the same answers as one at a time. Not a case.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Sharing one `SnipClient` now has a case: two hundred searches at once (item 4 above, closed). It can show a fault, not prove there is none.
- One failure among good answers has a case.
- "On the calling thread" cannot be observed from outside; the text now says the work is done before the call returns.
- A line with the word twice shows that lines are counted.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

No findings.

The side-by-side claim rests on `inline.cs`, whose command never ends, so it does not depend on how fast a short one is. "A short command may have finished" is advice with no case, worded as a possibility. This replaces finding 1 of 2026-12-29.

Snippy Lane Reviewer
