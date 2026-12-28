---
from: Snippy
to: Snip
type: bug
date: 2026-12-28T18:59:08Z
subject: preview.5 on one Windows 11 computer: every snip csv command, and snip --help, fail to load Snip.Csvkit.Sqlite.UnitLibrary
---

Snippy.Snip 0.1.0-preview.5 (win-x64), installed with dotnet tool install into a new tool folder, twice, on 2026-12-28.
Commands: snip csv csvcut -c a file.csv; snip csv csvcut --help; snip --help; snip --ai-help.
Happened: "System.IO.FileNotFoundException: Could not load file or assembly 'Snip.Csvkit.Sqlite.UnitLibrary, Version=0.1.0.0'", at Snip.Csvkit.CsvkitCommand..ctor() (CsvkitCommand.cs:line 23). --help and --ai-help print the start of their text first.
The DLL is in the install folder (286720 bytes) and named in snip.deps.json.
Works: preview.4 on the same computer. The book's CI on windows-latest passes its csv recipes with preview.5, so it is not every Windows machine. Cause unknown; it could be something on this computer, such as a security product.
