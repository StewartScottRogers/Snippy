<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: agents-list-what-snip-can-do

Verdict: accept

Reviewed by an AI that did not write it, against REVIEW.md, on 2026-12-24. Accepted by the author on 2026-12-24. Verified on Windows against Snippy.Snip 0.1.0-preview.2: 8 of 8 cases pass.

## Findings

1. Truth, fixed: the advice was to read the list again when `snip --version` changes. The preview prints `0.1.0` with no preview number, so that is no safe sign. The advice is now to read it in each session.
2. Truth, fixed: that `--output json` is refused had no case. One is added for `snip find`; the other eight ported commands were tried by hand and refuse it too.

2026-12-27, Snip 0.1.0-preview.4: every command is now ported, and `--ai-help output` no longer describes `--output json`. Cases and text follow.
