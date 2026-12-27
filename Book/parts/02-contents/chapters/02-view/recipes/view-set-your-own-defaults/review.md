<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: view-set-your-own-defaults

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 6 of 6 cases pass.

## Findings

1. Fitness, fixed: the Solution printed a path and never showed a default at work. It now shows what `snip view notes.txt` prints once the file is in place. That block is written by hand; the cases with `BAT_CONFIG_PATH` and `BAT_CONFIG_DIR` test the same output.
2. Truth, fixed: no case showed that the printed path is the one read. A case for each platform now does, with `BAT_CONFIG_DIR` in place of the reader's own folder.
3. Reader, fixed: the folder may not exist, and the file has no extension. Both are now said.
4. Not run: the cases for Linux and macOS.

2026-12-27, preview.4: line numbers set in the settings file now appear at a terminal and not in a pipe, as in bat (squeezing applies in both); the cases use `--decorations always`, two are new, and the Solution and the paragraph on pipes are corrected. The terminal output was checked in a Windows pseudo-console.
