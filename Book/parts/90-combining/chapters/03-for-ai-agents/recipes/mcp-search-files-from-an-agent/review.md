# Review: mcp-search-files-from-an-agent

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29). Read the safety text yourself before accepting: it sets the pattern for later MCP recipes.

1. "Not marked as an error" was untested: no program looked at `isError` on a search with no match. `agent.cs` prints it now (item 4).
2. The limits of the safety claim were understated. Cases now show that a file outside the starting folder is read and that environment variables are readable; the Discussion says how to guard against both (items 5, 7).
3. "The tools only read" had one refusal behind it. A write refusal has a case, and the general statement cites the server's README for the pinned version.
4. `after.cs` became `call.cs`; the check that the files survive is now `files:` on the refusal cases.
5. The reader was not told how to get `snip-mcp`, and `mcp.json` was named but not shown. Both are in the Discussion (item 8).
6. "AI" is spelled out; added when to use something else (items 9, 13).

Not held by a case: that no tool at all writes or starts a program (cited). The "Verified against" line gives `snip-mcp 0.1.0`, the version the server reports, not the package's preview.

Accepted by the author on 2026-12-29.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- Published. Real fault fixed: the page showed the Windows path separator as two backslashes.
- Published. The sentence on running as another user now cites the server's README.
- Cases added: the separator on each system; a full path; `-I` rewriting a file where it is allowed; `mcp.json` starting the server (this one needs nuget.org).
- Still cited, not cased: that no tool at all writes or starts a program.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept with minor findings, fixed by the reviewer

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

1. Case `the-settings-file-starts-the-server` still expected ten tools; the server has eleven, and the case failed on Linux and macOS (run 53237785954). The prose names no count and stands.

One case changed.

Snippy Lane Reviewer
