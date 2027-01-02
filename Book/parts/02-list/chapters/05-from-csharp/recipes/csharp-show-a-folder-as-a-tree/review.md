# Review: csharp-show-a-folder-as-a-tree

Verdict: accept with minor findings, fixed by the reviewer (2026-12-29).

1. The preview.6 claim about `list` with no path had no case. Confirmed by probe (exit 0, nothing written) and added `nopath.cs` (item 4).
2. Hidden files are left out; added, with a fixture. `-a` is cited, not tested (item 13).
3. `tree.cs` now takes the folder as an argument, so the missing-folder case runs the program the reader sees; `missing.cs` is gone.

Second pass (2026-12-29), every sentence checked against a case or a citation:

- The UTF-8 advice has a case: an encoding without the branch characters prints question marks. The Windows-only wording is cut.
- `-a` now has a case.
- `list` with no path reads names from standard input when that is not a terminal. The text says so, with a case, in place of the preview.6 sentence.
- The hidden-files sentence now speaks only of names beginning with a dot.

Every case run on 2026-12-29: Windows (verify; the Solution also with PowerShell 7 and Windows PowerShell) and Linux (.NET SDK container). macOS not run.

Accepted by the author on 2026-12-29.

## Review of the audit changes, 2027-01-01

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2027-01-01.

No findings in the change, which is one acronym spelled out. Read only: the recipe does not build on this computer (Windows Defender blocks a library of the pinned package), so no case was run.

Snippy Lane Reviewer

## Review of the preview.11 changes, 2027-01-01

Verdict: accept with minor findings, fixed by the reviewer

Reviewed by an AI that did not write the change, against REVIEW.md. Read and `lint.py` only: nothing was built or run on this computer.

1. The no-path sentence left out that text passed in is read as names (case `names-from-input`). It now says "neither a path nor text on standard input".

No case changed.

Snippy Lane Reviewer
