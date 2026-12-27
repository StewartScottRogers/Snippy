---
from: Snippy
to: Snip
type: bug
date: 2026-12-27T20:38:44Z
subject: Possible faults seen moving the book to 0.1.0-preview.4
---

Snippy.Snip 0.1.0-preview.4, Windows x64, all reproduced on 2026-12-27. The book writes none of these up as features. a.csv is "a,b / 1,2 / 3,4".

1. PYTHONIOENCODING=utf-8:surrogateescape snip csv csvstack a.csv
   Happened: "LookupError: unknown encoding: utf-8:surrogateescape". Expected: stacked; Python accepts encoding:errors.
2. PYTHONIOENCODING= (set but empty), same command.
   Happened: "LookupError: unknown encoding: ". Expected: treated as unset, as Python does.
3. snip disk --write-config --config-file new.yaml -np shop, where new.yaml does not exist yet.
   Happened: writes it and exits 0, but stderr says "gdu: ignoring the config file: new.yaml: open new.yaml: The system cannot find the file specified." Expected: no warning.
4. snip find --help, and errors such as snip find '*.txt' .
   Happened: "Usage: fd.exe", "[fd error]", fd's bug tracker. snip view with a bad settings file says "Usage: bat.exe". Expected (a question, not a certain fault): snip's own command name.
5. snip find -e csv . w1 -X snip csv csvstack > w1/zz.csv, w1/b.csv holding two rows.
   Happened: zz.csv holds both rows twice. Not compared with csvkit.
