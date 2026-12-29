# Review: csharp-read-records-as-objects

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A name that is a number (`1984`) became a JSON number and `GetString` threw. The program now passes `--infer-none`, parses the quantity itself and builds `StockItem` records; the solution's data holds such a name (items 4, 5).
2. With `--infer-none`, `sort -nr` ordered the quantities as text (7, 5, 3, 12), which the case caught. The program sorts with `OrderByDescending`.
3. The `no-records` case would have passed had `data` written `[]`. The program now prints `no records` in that branch, so the case fails if it does (item 4).
4. The sentence on serializing was vague and uncited. It now says what needs source generation and cites Microsoft (item 5). A probe confirmed `JsonSerializer.Deserialize` throws in a file-based app.
5. Added when to use `snip` itself (item 13).

For the author: the key says "objects"; the program now builds records of its own, so it can stand.

Accepted by the author on 2026-12-29.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Published. One case added, prose unchanged: without `--infer-none` the name is a number; nothing cannot be parsed; `JsonSerializer` throws.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.
