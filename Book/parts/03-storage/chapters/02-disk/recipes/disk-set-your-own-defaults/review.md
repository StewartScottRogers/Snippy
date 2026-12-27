<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: disk-set-your-own-defaults

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 11 of 11 cases pass.

## Findings

1. Reader, fixed: "your home folder" was all the reader learned about where the file goes. The path is now given for Linux, macOS and Windows. Checked with a home folder made for the purpose, not the real one.
2. Reader, fixed: gdu reads the same file, so `non-interactive` in it would affect gdu's screen as well. The recipe says so.
3. Truth, fixed: the pattern for `src` would also have passed with `src/target` counted. A new case lists the files that are left, with their sizes.

2026-12-27, preview.4: `--write-config` is now ported. The case `writing-it-is-not-ported` is replaced by cases for writing, rewriting and a failed write (exit 1), and the text describes it.
