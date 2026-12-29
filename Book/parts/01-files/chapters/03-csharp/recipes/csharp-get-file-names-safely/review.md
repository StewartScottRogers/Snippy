# Review: csharp-get-file-names-safely

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `find -e txt` also listed a folder named like a text file. The program now passes `-t f`, and a fixture `drafts.txt/` proves it (items 1, 4).
2. A failed `find` printed `0 files`. The program now writes the message and returns the code, with a case (item 4).
3. The Discussion said paths differ by system. `find` prints `/` on Windows too, so the replacement and the paragraph are gone. On Linux the replacement would also have damaged a name that holds a backslash (item 5).
4. A line break in a name is possible on macOS as on Linux; the sentence now says so.
5. Added that hidden and ignored files are left out, and that the extension matches in either case, with a case (item 13). `-I` for ignored files is cited, not tested.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- A folder named like a file without `-t f`, `-H`, `-I`, hidden and ignored files, and NUL in a name now have cases (item 5 above, closed).
- A name with a line break has a case on Linux and macOS; Windows cannot hold such a name.
- "No promised order" is replaced by what the program does.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
