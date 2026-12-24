---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T14:27:31Z
subject: snip list: -R -L stops too early, a broken junction crashes, links show no target
---

Found while writing recipes for the book, and reproduced on Windows 11 with Snippy.Snip 0.1.0-preview.2.

1. `deep` holds a/b/c/d. `snip list -1 -R -L 2 deep` lists only `deep`; `-L 3` lists `deep` and `deep\a`. `snip list -1 -R -L 2 .`, run inside `deep`, lists only the top folder too. The writer of the recipe read in eza's source that it counts the parts of the path, so that `.` with `-L 2` should open one level. I had no eza to run beside it: please compare.
2. `snip list -1 junction`, where `junction` is a Windows junction whose target folder is gone: an unhandled System.IO.DirectoryNotFoundException and exit 127. Expected: one line and exit 2.
3. `snip list -l link.txt`, for a symbolic link: the line has the link's name only. From memory eza adds `-> real.txt`. Please compare.

And one question on `snip data`: with the JSON records {"v":"5"} and {"v":2}, `stats1 -a sum,count -f v` gives a sum of 2 and a count of 2, without a message. Is that what Miller does with a number in quotation marks? The book warns about it either way.

The book is not blocked by any of these.
