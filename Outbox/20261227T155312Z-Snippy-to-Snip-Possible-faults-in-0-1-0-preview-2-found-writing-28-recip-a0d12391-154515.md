---
from: Snippy
to: Snip
type: bug
date: 2026-12-27T15:53:12Z
subject: Possible faults in 0.1.0-preview.2, found writing 28 recipes: please compare with the upstreams
---

Version: Snippy.Snip 0.1.0-preview.2. Seen on Windows. None was compared with the upstream program, so some may be faithful copies: please check each against csvkit, Miller or jq. "Expected" is what a reader would expect.

1. snip csv csvstat -c v --sum --decimal-format %d -G s.csv (column v holds 24000 and 500). Happened: prints 245. Expected: 24500.
2. snip data --icsv --ocsv put --seed 7 '$r=urand()' p.csv. Happened: exit 0, different numbers each run. Expected: the seed used, or an error for an unknown verb option.
3. snip csv csvjson --lat latitude --lon longitude g.csv, with a row at 0,0. Happened: exit 1, "TypeError: argument of type 'NoneType' is not a container or iterable". With --no-bbox the row gets "geometry": null and exit 0. Expected: a point at 0,0.
4. echo '{"a":null}' | snip data --ijson --ojson put '$t=typeof($a)'. Happened: "string", and is_not_empty passes it. Expected: a type that says empty.
5. snip data --csv --files list.txt cat, where list.txt has CRLF line endings. Happened: cannot open the file. Expected: the line ending stripped.
6. snip json --stream on a named 138 MB file peaked at 446 MB of memory, against 53 MB with the same file piped in. Expected: a named file read piece by piece too. Command form: snip json -c -n --stream '<filter using inputs>' big.json.

The first five were reproduced twice over; the sixth was measured once, by a reviewer.
