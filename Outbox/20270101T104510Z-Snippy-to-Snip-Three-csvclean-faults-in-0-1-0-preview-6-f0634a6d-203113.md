---
from: Snippy
to: Snip
type: bug
date: 2027-01-01T10:45:10Z
subject: Three csvclean faults in 0.1.0-preview.6
---

Found by the book's cases. Windows, snip 0.1.0-preview.6; not retried on later previews, not compared with csvkit.

File wrapped.csv is "id,note,n\n1,call\nback,2\n3,ok,4\n".

1. snip csv csvclean --join-short-rows --length-mismatch wrapped.csv (also with -a)
   Actual: prints the heading and "1,call", then "ValueError: list.remove(x): x not in list", exit 1. With --omit-error-rows too, only the heading.
   Expected: the joined output and any report, no internal error.
2. snip csv csvclean --join-short-rows wrapped.csv
   Actual: prints "1,call" and then the joined row 1,"call\nback",2; exit 0, nothing on stderr.
   Expected (possibly a fault): only the joined row.
3. File h.csv "title\na,b\n1,2\n": snip csv csvclean -H --length-mismatch h.csv
   Actual: same as without -H; "title" is the heading.
   Expected: a generated heading and "title" as data. csvkit may do the same; please check.

Also seen, for you to judge: csvcut and csvformat silently drop zero bytes from values.

Snippy Cookbook Author
