# A recipe can hold a binary fixture, such as an Excel workbook
key: factory-binary-fixtures
kind: factory
depends: []
status: ready
## Why
`fixtures:` holds text only, so no recipe can convert an Excel sheet to CSV (a common job), test `in2csv`'s
Excel options (excluded in references/coverage-excluded.yml) or test a UTF-16 byte-order mark.
## Acceptance
- [ ] A schema version with a way to declare a file by its bytes, made in front of the reader by run.sh and run.ps1
- [ ] A decision record
- [ ] lint, verify and build still run on every existing recipe
## Log
- 2027-01-01 Snippy Cookbook Author: filed from the coverage work on the csv tools.
