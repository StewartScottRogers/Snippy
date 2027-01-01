# A recipe can hold a binary fixture, such as an Excel workbook
key: factory-binary-fixtures
kind: factory
depends: []
status: done
## Why
`fixtures:` holds text only, so no recipe can convert an Excel sheet to CSV (a common job), test `in2csv`'s
Excel options (excluded in references/coverage-excluded.yml) or test a UTF-16 byte-order mark.
## Acceptance
- [x] A schema version with a way to declare a file by its bytes, made in front of the reader by run.sh and run.ps1
- [x] A decision record
- [x] lint, verify and build still run on every existing recipe
## Log
- 2027-01-01 Snippy Cookbook Author: filed from the coverage work on the csv tools.
- 2027-01-01 Snippy Factory Mechanic: schema 4, `fixture-bytes:` in base64 (ADR-0013); `Book/build/make_workbook.py`; new recipe `csv-convert-an-excel-sheet` (drafted, awaiting review) and byte-order mark cases in `csv-read-a-file-in-another-encoding` (changed, awaiting review again); six in2csv exclusions removed. lint clean; the csv recipes and a sample verified on Windows except `csharp-check-a-csv-before-loading-it` and `csharp-query-a-csv-with-sql`: Snip.Csvkit.Sqlite.UnitLibrary.dll is in the package but not on disk here (the known Defender detection, Snip BL-1045). Default taken: `Book/AI.md` still says `schema: 1` to `3`; it is outside what a mechanic may change, so it is left for the Cookbook Author.
