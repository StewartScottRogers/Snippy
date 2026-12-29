# Review: csharp-find-duplicate-files

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A folder that is not there gave no output, no message and exit 0. The program now writes `StandardError`, and the Discussion says the code is 0, with a case (items 4, 5).
2. Said that empty files form a group and that hidden files are not looked at, with a case (item 13). `-z` and `-a` are cited, not tested.
3. `find` and `duplicates` print `/` on Windows, so the replacement of backslashes is gone. `--` now comes before the folder.
4. The loop advanced its counter inside an expression; rewritten so each step reads on its own.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- `-z` and `-a` now have cases (item 2 above, closed).
- "Nothing is deleted" is checked by the Solution case's files.
- "The order is not promised" could not be cased; it now says only that the program sorts.
- Exit code 0 for a missing folder is what duff does (its main() exits with success), not a Snip fault.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.
