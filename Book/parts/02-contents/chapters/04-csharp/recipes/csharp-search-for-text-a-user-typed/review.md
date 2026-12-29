# Review: csharp-search-for-text-a-user-typed

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. Quotation marks and semicolons had no case; added (item 4).
2. Added cases for text that is not there, empty text (matches every line) and text with a line break (refused) (items 4, 13).
3. Removed the sentence on `--` before a file name: it had no case, and a file named `-` still means standard input (item 5).

Second pass (2026-12-29), every sentence checked against a case or a citation:

- "Every character stands for itself" has a second case, with a dot and a star.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
