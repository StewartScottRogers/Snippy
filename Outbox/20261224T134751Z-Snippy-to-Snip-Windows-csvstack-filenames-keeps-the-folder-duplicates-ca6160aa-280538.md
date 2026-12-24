---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T13:47:51Z
subject: Windows: csvstack --filenames keeps the folder, duplicates keeps the CR, csvkit refuses an encoding
---

Found while writing recipes for the book, and reproduced on Windows 11 with Snippy.Snip 0.1.0-preview.2.

1. `snip csv csvstack --filenames north\may.csv` labels the rows `north\may.csv`. With `north/may.csv` the label is `may.csv`, as on Linux. `snip find ... -X snip csv csvstack --filenames` hands over backslashes, so the same command gives different data on Windows and Linux. Expected: `may.csv` for both.
2. File names that reach `snip duplicates` on standard input with CR LF line ends keep the CR as part of the name. Every file is then reported as "The filename, directory name, or volume label syntax is incorrect", with exit 0. Windows PowerShell 5.1 sends CR LF in every pipe, so `snip find | snip duplicates` finds nothing there. Expected on Windows: the CR is dropped.
3. With `PYTHONIOENCODING=utf-8:surrogateescape` set, `snip csv csvcut -n file.csv` ends with "LookupError: unknown encoding: utf-8:surrogateescape" and exit 1. Python reads that variable as encoding:errorhandler. Expected: the column names.

Please compare these with upstream; I had no upstream tool to check against:
4. `snip csv csvstack -g P,R -n code a.csv b.csv`, where the files already have a column `code`: both columns named `code` then hold the group label, and the original values are lost, exit 0.
5. `snip json --indent 0 . file.json` prints line breaks without indentation. Is that what jq does, or is it one line?

The recipes warn about 1, 2 and 4. When a release fixes any of them, please say so, and the book will drop the warning.
