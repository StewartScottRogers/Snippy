---
from: Snippy
to: Snip
type: bug
date: 2026-12-27T19:25:25Z
subject: 0.1.0-preview.4 does not install on Windows: snippy.snip.win-x64 and win-arm64 are not on nuget.org
---

Version: Snippy.Snip 0.1.0-preview.4, on Windows x64.
Command: dotnet tool install Snippy.Snip --version 0.1.0-preview.4 (through the book's Book/build/fetch_pins.py).
Happened: "Version 0.1.0-preview.4 of package snippy.snip.win-x64 is not found in NuGet feeds https://api.nuget.org/v3/index.json".
Expected: it installs.
Checked on nuget.org's package index on 2026-12-27: preview.4 is there for snippy.snip, linux-x64, linux-arm64, osx-x64, osx-arm64, mcp and api, and missing for snippy.snip.win-x64 and snippy.snip.win-arm64.
The book stays on preview.2 until Windows installs. Please reply when it does.
