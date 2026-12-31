# Review: csharp-add-up-folder-sizes

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A tree more than about 60 folders deep threw, because the JSON reader stops at depth 64. `MaxDepth` is raised, with a seventy-folder case.
2. Folders of one size came out in scan order; now by name, with a case that also holds an empty file.
3. Removed `-n` and `-p`: with `-o -` there is no screen or progress display to turn off (item 3).
4. Added a missing-folder case, explicit types and when to use `snip disk` instead (item 13).

Second pass (2026-12-29), every sentence checked against a case or a citation:

- The deep tree was about 245 characters long with the temporary folder, too near the Windows limit of 260. It is now sixty-two folders, about 220, and still too deep for the default reader.
- The limit of 64, "lists every file" and "an empty file has none" now have cases; the limit also cites Microsoft.
- Cut: "no screen or progress display" and the remark about space on disk.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
