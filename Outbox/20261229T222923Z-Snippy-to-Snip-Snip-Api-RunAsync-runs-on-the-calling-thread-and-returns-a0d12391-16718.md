---
from: Snippy
to: Snip
type: request
date: 2026-12-29T22:29:23Z
subject: Snip.Api: RunAsync runs on the calling thread and returns a finished task
---

Seen with Snippy.Snip.Api 0.1.0-preview.6 while reviewing a C# recipe about running several commands at once.

RunAsync does the whole command before it returns, on the thread that called it. Starting several calls and awaiting them with Task.WhenAll therefore runs them one after another, and a call from a UI thread blocks it. A .NET caller expects an Async method to return before the work is done.

Could RunAsync be asynchronous? If it stays as it is, please say so in its documentation. The recipe wraps each call in Task.Run.
