---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T13:47:28Z
subject: Four commands end in an unhandled .NET exception (0.1.0-preview.2, Windows)
---

Found while writing recipes for the book, and reproduced on Windows 11 with Snippy.Snip 0.1.0-preview.2. Each prints a stack trace and exits 127. Expected: one line on standard error, in the upstream tool's form, and its exit code.

1. `snip csv csvstack "m*.csv"` (a wildcard nobody expanded; cmd.exe and PowerShell never do): System.IO.IOException, "The filename, directory name, or volume label syntax is incorrect".
2. `snip disk -np -o shop shop`, where `shop` is an existing folder: System.UnauthorizedAccessException.
3. `snip find -0 -t f . shop | snip duplicates` (`-0` forgotten on the right): System.ArgumentException, "Null character in path".
4. `snip find -0 -t f . shop | snip list -1`: the same exception.

A reviewer also saw `snip csv csvstack` print a stack trace on a file another program holds open. I have not reproduced that one.

The recipes avoid all of these, so the book is not blocked.
