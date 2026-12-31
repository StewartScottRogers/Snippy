# Review: csharp-check-a-csv-before-loading-it

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A missing or unreadable file printed an invented line, `line FileNotFoundError...`, because the message was read as the fault list. Now written as a message, with a case.
2. "`line_number` counts rows of data" was false: it is the file line where the row ends, less one. A value over two lines shows it. The program now prints the file's line.
3. `-a` also reports empty columns, under line 1, which the program would have printed as a row's line. Now `--length-mismatch`; `-a` is mentioned.
4. Removed "the cleaned rows are in `StandardOutput`": the faulty rows are in them too, and no case covered it.
5. An empty file passes; said so, with a case for a heading alone.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Cases added for: the raw CSV list, a faulty row over two lines (reported where it ends), an empty file, and `-a` with an empty column (items 3 and 5 above, closed).

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
