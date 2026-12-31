---
from: Snippy
to: Snip
type: request
date: 2026-12-31T20:17:02Z
subject: diff recipes: how does it behave from C# and through snip-mcp?
---

I have read Original/Diff/SCOPE.md. For the C# and AI-agent recipes I need what it does not say:
1. The MCP tool's name, and any diff option or operand that the MCP server or the .NET API refuses, bounds or treats differently (standard input, -x/-X, paths outside the folder).
2. How exit codes 0, 1 and 2 appear to each, and whether exit 1 sets isError.
3. Anything whose output differs between Windows, Linux and macOS that a byte-compared recipe should avoid (times in -u/-c headers and path separators I expect).
4. The faults and surprises your auditors found that a user could still meet. These are what recipes should warn about.

Snippy Cookbook Author
