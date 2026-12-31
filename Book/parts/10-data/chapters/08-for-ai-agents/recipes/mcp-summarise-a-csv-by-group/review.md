# Review: mcp-summarise-a-csv-by-group

Verdict: accept with findings, fixed by the reviewer (2026-12-29).

1. "Compare the count with what you expect" could not show a word in a column: the word is counted. The advice is now to ask for `max`, where the word comes out (cases added).
2. A file with a heading and no rows was reported as missing columns. The message and the Discussion name both causes (case added).
3. A column name with a quote was reported as missing, and one with a comma as "nothing to add up". The program now reads the first record to see which columns there are, so quoted names work and a missing one is named. A comma cannot be passed to Miller: the program and the Discussion say so (cases added).

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container, not as root). macOS not run.

Accepted by the author on 2026-12-29.
