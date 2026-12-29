# Review: csharp-search-for-text-a-user-typed

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. Quotation marks and semicolons had no case; added (item 4).
2. Added cases for text that is not there, empty text (matches every line) and text with a line break (refused) (items 4, 13).
3. Removed the sentence on `--` before a file name: it had no case, and a file named `-` still means standard input (item 5).

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
