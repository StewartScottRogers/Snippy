<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: fuzzy-find-a-line-from-a-few-letters

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 10 of 10 cases pass.

## Findings

1. Truth, fixed: the sentence on what ranks higher had no case of its own. A case with four lines of equal length now shows it.
2. Truth, fixed: "one capital in a term" was tested with two capitals. The two cases now use `Rm`.

2026-12-27, Snip 0.1.0-preview.4: without `-f` the interactive finder now opens, as fzf does. The case that expected exit 2 is replaced by one with `-q`, `-1` and `-0`, which never opens it. That the finder opens has no case and rests on the fzf citation and Snip's help.

2026-12-29, `--man` added, reviewed by an AI that did not write it. Fixed, Reader: "Piped like this" pointed to a command the text does not show. The paragraph moved above the closing one. What `--man` does at a terminal was not tried. Accept, pending the author.

Accepted by the author on 2026-12-29.
