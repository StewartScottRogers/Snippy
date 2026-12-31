# Review: mcp-find-files-by-name-or-age

Verdict: accept with findings, fixed by the reviewer (2026-12-29).

1. With one folder of two missing, `snip_find` exits 0 with a warning, and `find.cs` dropped it. The program now counts any warning as failure (item 5).
2. A folder that cannot be opened was skipped in silence. The program passes `--show-errors`, which names it.
3. A name with a line break became two paths. The program passes `--print0`.
4. The `-l` refusal moved to `call.cs`, since `fd` refuses `-l` beside `--print0` for another reason.

- The unreadable folder and the line break are cased on Linux and macOS only.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container, not as root). macOS not run.

Accepted by the author on 2026-12-29.
