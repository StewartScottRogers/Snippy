# Review: csharp-add-up-folder-sizes

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A tree more than about 60 folders deep threw, because the JSON reader stops at depth 64. `MaxDepth` is raised, with a seventy-folder case.
2. Folders of one size came out in scan order; now by name, with a case that also holds an empty file.
3. Removed `-n` and `-p`: with `-o -` there is no screen or progress display to turn off (item 3).
4. Added a missing-folder case, explicit types and when to use `snip disk` instead (item 13).

A case fixture path is long (the deep tree); watch it on a Windows machine without long paths.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
