# Review: csharp-get-file-names-safely

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. `find -e txt` also listed a folder named like a text file. The program now passes `-t f`, and a fixture `drafts.txt/` proves it (items 1, 4).
2. A failed `find` printed `0 files`. The program now writes the message and returns the code, with a case (item 4).
3. The Discussion said paths differ by system. `find` prints `/` on Windows too, so the replacement and the paragraph are gone. On Linux the replacement would also have damaged a name that holds a backslash (item 5).
4. A line break in a name is possible on macOS as on Linux; the sentence now says so.
5. Added that hidden and ignored files are left out, and that the extension matches in either case, with a case (item 13). `-I` for ignored files is cited, not tested.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
