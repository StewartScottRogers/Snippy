# Review: csharp-check-a-csv-before-loading-it

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A missing or unreadable file printed an invented line, `line FileNotFoundError...`, because the message was read as the fault list. Now written as a message, with a case.
2. "`line_number` counts rows of data" was false: it is the file line where the row ends, less one. A value over two lines shows it. The program now prints the file's line.
3. `-a` also reports empty columns, under line 1, which the program would have printed as a row's line. Now `--length-mismatch`; `-a` is mentioned.
4. Removed "the cleaned rows are in `StandardOutput`": the faulty rows are in them too, and no case covered it.
5. An empty file passes; said so, with a case for a heading alone.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
