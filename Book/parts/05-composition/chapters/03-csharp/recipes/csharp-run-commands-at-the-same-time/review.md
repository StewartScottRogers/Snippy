# Review: csharp-run-commands-at-the-same-time

Verdict: accept with minor findings, fixed by the reviewer. The draft was wrong in its main point; the author may wish to read it again (2026-12-29).

1. Nothing ran at the same time. In preview.6 `RunAsync` runs on the calling thread and returns a finished task (`SnipClient.cs` at `v0.1.0-preview.6`, and `inline.cs`), so `Task.WhenAll` ran the searches in turn. Each call now goes through `Task.Run`.
2. A failed search printed `failed` without the command's message. It now writes it, and the case checks.
3. No case can show that the searches overlap without timing them; the claim no longer says it, and no speed is promised.
4. Sharing one `SnipClient` was probed: 8,000 mixed commands, 32 at a time, on Windows, gave the same answers as one at a time. Not a case.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
