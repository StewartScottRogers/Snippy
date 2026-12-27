<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: pipelines-pick-a-file-from-a-few-letters

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 9 of 9 cases pass.

## Findings

1. Truth, fixed: the best match was also first in the list from `snip find`, so the case did not show any ranking. A fixture folder is renamed from `web` to `app`, and the best match now comes second in the list.
2. The order of the matches is the same with `/` and with a backslash for these paths: the same list was ranked both ways on Windows.
3. Truth, fixed: `-t f` had no case. One is added.
4. Truth, fixed: Windows PowerShell 5.1 turns accented letters into question marks in a pipe, with no message. A warning is added. No case can show it; tried by hand in 5.1 and 7.6.6.

2026-12-27, Snip 0.1.0-preview.4: `snip find` now prints `/` on Windows when `MSYSTEM` is set, as fd does, and takes `--path-separator`. The Windows case clears `MSYSTEM`; a case and two paragraphs are added. The remark about Git Bash rewriting a lone `/` has no case.
