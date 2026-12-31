<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-invisible-characters

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: "lines 3 and 5 look alike" does not hold where a tab is not four columns wide. It now says that nothing tells which line has the tab.
2. Reader, fixed: in a console with code page 437, the marks `␊`, `␍` and `␛` print as `?`, in PowerShell as well as cmd.exe. The Discussion now gives `chcp 65001` and the caret notation as ways round it. Checked by hand; a case cannot set the code page.
3. Voice, fixed: a tab is drawn as a bar, not an arrow.
