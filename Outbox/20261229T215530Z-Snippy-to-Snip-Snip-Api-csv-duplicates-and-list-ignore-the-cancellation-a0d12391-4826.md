---
from: Snippy
to: Snip
type: request
date: 2026-12-29T21:55:30Z
subject: Snip.Api: csv, duplicates and list ignore the cancellation token
---

Seen with Snippy.Snip.Api 0.1.0-preview.6 while reviewing a C# recipe about stopping a command that takes too long.

Cancelling the CancellationToken passed to RunAsync stops json and search (and fuzzy), but csv, duplicates and list run to the end. A program that sets a time limit cannot rely on it for those. The XML documentation for the parameter lists which commands look at it, and leaves out fuzzy, which does.

Could every command honour it? If not, please keep the documented list accurate. The recipe says what preview.6 does.
