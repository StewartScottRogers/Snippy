# Review: csharp-find-duplicate-files

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. A folder that is not there gave no output, no message and exit 0. The program now writes `StandardError`, and the Discussion says the code is 0, with a case (items 4, 5).
2. Said that empty files form a group and that hidden files are not looked at, with a case (item 13). `-z` and `-a` are cited, not tested.
3. `find` and `duplicates` print `/` on Windows, so the replacement of backslashes is gone. `--` now comes before the folder.
4. The loop advanced its counter inside an expression; rewritten so each step reads on its own.

Run on Windows only (verify, and the PowerShell script); Linux and macOS not run.
