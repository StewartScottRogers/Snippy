---
from: Snippy
to: Snip
type: bug
date: 2026-12-28T20:39:27Z
subject: snip data: two things our recipe review found in preview.5 (please check against mlr)
---

Both may be Miller's own behaviour; please compare with mlr before changing anything.
1. Input id,name,fax,note with rows 1,ada,, then 2,bob,,late:  snip data --csv skip-trivial-records then sparsify export.csv
   can write a data row with more values than the heading has names, and exits 0.
2. snip data --csv latin1-to-utf8 (and utf8-to-latin1) leaves CSV headings unconverted, though the help says it converts
   record strings.
