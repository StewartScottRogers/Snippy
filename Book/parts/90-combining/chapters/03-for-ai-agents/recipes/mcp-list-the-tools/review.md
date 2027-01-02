# Review: mcp-list-the-tools

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. "Pass `--help` to get them" was false for two tools: `snip_csv` refuses `--help` alone (exit 2) and `snip_duplicates` answers it with exit 1. A `snip_data` verb has its own help. The Discussion says what each wants; cases for all ten tools and the verb (items 4, 5).

- Cited, not cased: that the server does not confine what a command reads (a sibling recipe cases it).

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container, not as root). macOS not run.

Accepted by the author on 2026-12-29.

## Review of the preview.11 changes, 2027-01-01

Verdict: accept with minor findings, fixed by the reviewer

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

1. The server has eleven tools, but `help.cs` asked only ten for help: `snip_diff` was missing. Added to the program, and the claim now says nine answer `--help`. The new line has not yet been run (items 4, 5).
2. A comment in `schema.cs` said ten tools.

One case changed.

Snippy Lane Reviewer
