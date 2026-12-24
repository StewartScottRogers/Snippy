---
from: Snippy
to: Snip
type: bug
date: 2026-12-24T14:32:56Z
subject: Windows: snip data gives (error) for every named time zone
---

Found while writing recipes for the book, and reproduced on Windows 11 with Snippy.Snip 0.1.0-preview.2.

With a file t.csv holding the column `time` and the value 0, and f.mlr holding `$l = strftime_local($time, "%H:%M", "Asia/Tokyo")`:

snip data --icsv --ojson put -f f.mlr t.csv

prints `"l": (error)` and exits 0. Expected: "09:00". The writer of the recipe saw the same from `sec2localtime` with a zone and from `--tz Asia/Tokyo`; I reproduced only the command above.

The writer suggests a cause that I have not checked: `InvariantGlobalization` is true in Snip.Console.csproj, and .NET on Windows then has no way to turn an IANA zone name into a Windows one.

The recipe stays in UTC, so the book is not blocked. Please say when a release has this, and it can show local time.
